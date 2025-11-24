using AssetRipper.Primitives;
using AssetsTools.NET;

namespace USCSandbox.Processor
{
    public class BlobManager
    {
        private readonly List<AssetsFileReader> _segmentReaders;
        private readonly UnityVersion _engVer;

        public List<BlobEntry> Entries;

        public BlobManager(List<byte[]> segments, UnityVersion engVer)
        {
            _segmentReaders = new List<AssetsFileReader>(segments.Count);
            foreach (var segment in segments)
            {
                _segmentReaders.Add(new AssetsFileReader(new MemoryStream(segment)));
            }
            _engVer = engVer;

            var tableReader = _segmentReaders[0];

            var count = tableReader.ReadInt32();

            Entries = new List<BlobEntry>(count);
            for (var i = 0; i < count; i++)
            {
                Entries.Add(new BlobEntry(tableReader, engVer));
            }

            for (var i = 0; i < Entries.Count; i++)
            {
                var e = Entries[i];
                if (e.Segment >= _segmentReaders.Count)
                {
                    continue;
                }

                var reader = _segmentReaders[e.Segment];
                reader.BaseStream.Position = e.Offset;
            }

        }

        public byte[] GetRawEntry(int index)
        {
            var e = Entries[index];
            var reader = _segmentReaders[e.Segment];
            reader.BaseStream.Position = e.Offset;
            return reader.ReadBytes(Entries[index].Length);
        }

        public ShaderParams GetShaderParams(int index)
        {
            var blobEntry = GetRawEntry(index);
            var r = new AssetsFileReader(new MemoryStream(blobEntry));
            return new ShaderParams(r, _engVer, true);
        }

        public ShaderSubProgram GetShaderSubProgram(int index)
        {
            var blobEntry = GetRawEntry(index);
            var r = new AssetsFileReader(new MemoryStream(blobEntry));
            return new ShaderSubProgram(r, _engVer);
        }
    }
}