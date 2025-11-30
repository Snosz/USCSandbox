namespace USCSandbox.Processor
{
    public static class UnityShaderConstants
    {
        // TODO: there are more, but they aren't included by default
        public static readonly HashSet<string> BUILTIN_TEXTURE_NAMES = new()
        {
            "unity_Lightmap",
            "unity_LightmapInd",
            "unity_ShadowMask",
            "unity_DynamicLightmap",
            "unity_DynamicDirectionality",
            "unity_DynamicNormal",
            "unity_SpecCube0",
            "unity_SpecCube1",
            "unity_ProbeVolumeSH",
            "_GlossyEnvironmentCubeMap",
            "urp_ReflProbes_Atlas",

            // Shadows.hlsl
            "_ScreenSpaceShadowmapTexture",
            "_MainLightShadowmapTexture",
            "_AdditionalLightsShadowmapTexture"
        };

        // TODO: same here
        public static readonly HashSet<string> BUILTIN_CBUFFER_NAMES = new()
        {
            "UnityPerCamera",
            "UnityPerCameraRare",
            "UnityLighting",
            "UnityLightingOld",
            "UnityShadows",
            "UnityPerDraw",
            "UnityStereoGlobals",
            "UnityStereoEyeIndices",
            "UnityStereoEyeIndex",
            "UnityPerDrawRare",
            "UnityPerFrame",
            "UnityFog",
            "UnityLightmaps",
            "UnityReflectionProbes",
            "UnityProbeVolume",
            "LightShadows"
        };

        // these start showing up in $Globals in later versions (2020+?)
        // there's a lot so obviously incomplete
        public static readonly HashSet<string> INCLUDED_UNITY_PROP_NAMES = new()
        {
            // UnityInput.hlsl
            "unity_ObjectToWorld",
            "unity_WorldToObject",
            "unity_MatrixVP",
            "unity_MatrixV",
            "unity_MatrixInvV",
            "glstate_matrix_projection",
            "glstate_matrix_transpose_modelview0",
            "unity_Lightmap_HDR",
            "unity_DynamicLightmap_HDR",
            "unity_SpecCube0_HDR",
            "unity_SpecCube1_HDR",
            "unity_SpecCube0_BoxMax",
            "unity_SpecCube0_BoxMin",
            "unity_SpecCube0_ProbePosition",
            "unity_SpecCube1_BoxMax",
            "unity_SpecCube1_BoxMin",
            "unity_SpecCube1_ProbePosition",
            "unity_LightmapST",
            "unity_DynamicLightmapST",
            "_PrevViewProjMatrix",
            "unity_SpriteColor",
            "unity_WorldTransformParams",
            "unity_OrthoParams",
            "glstate_lightmodel_ambient",
            "_NonJitteredViewProjMatrix",
            "_NonJitteredViewProjMatrixStereo",
            "_ViewProjMatrixStereo",
            "unity_AmbientSky",
            "_RTHandleScale",
            "unity_MatrixPreviousM",
            "unity_MotionVectorsParams",
            "unity_SpriteProps",
            "unity_CameraInvProjection",
            "unity_CameraToWorld",
            "_ScreenSize",

            "unity_SHAr",
            "unity_SHAg",
            "unity_SHAb",
            "unity_SHBr",
            "unity_SHBg",
            "unity_SHBb",
            "unity_SHC",

            "_Time",
            "_SinTime",
            "_CosTime",
            "_ProjectionParams",
            "_ScreenParams",
            "_WorldSpaceCameraPos",
            "_ZBufferParams",
            "_LightPositionRange",
            "_PPLAmbient",
            "unity_DeltaTime",
            "_TimeParameters",
            "_LastTimeParameters",
            "_ScaleBias",
            "_ScaleBiasRt",

            // Input.hlsl
            "_GlossyEnvironmentColor",
            "_GlossyEnvironmentCubeMap_HDR",
            "_SubtractiveShadowColor",
            "_ScaledScreenParams",
            "_GlobalMipBias",
            "_AlphaToMaskAvailable",
            "_MainLightPosition",
            "_MainLightColor",
            "_MainLightOcclusionProbes",
            "_MainLightLayerMask",
            "_AmbientOcclusionParam",
            "_AdditionalLightsCount",
            "_FPParams0",
            "_FPParams1",
            "_FPParams2",

            "urp_ZBins",
            "urp_Tiles",
            "urp_ReflProbes_Count",
            "urp_ReflProbes_BoxMin",
            "urp_ReflProbes_BoxMax",
            "urp_ReflProbes_ProbePosition",
            "urp_ReflProbes_MipScaleOffset",

            "_RenderingLayerMaxInt",
            "unity_RenderingLayer",
            "unity_MatrixInvVP",

            "_AdditionalLightsPosition",
            "_AdditionalLightsColor",
            "_AdditionalLightsAttenuation",
            "_AdditionalLightsSpotDir",
            "_AdditionalLightsOcclusionProbes",
            "_AdditionalLightsLayerMasks",

            // Shadows.hlsl
            "_MainLightWorldToShadow",
            "_CascadeShadowSplitSpheres0",
            "_CascadeShadowSplitSpheres1",
            "_CascadeShadowSplitSpheres2",
            "_CascadeShadowSplitSpheres3",
            "_CascadeShadowSplitSphereRadii",

            "_MainLightShadowOffset0",
            "_MainLightShadowOffset1",
            "_MainLightShadowParams",
            "_MainLightShadowmapSize",

            "_AdditionalShadowOffset0",
            "_AdditionalShadowOffset1",
            "_AdditionalShadowFadeParams",
            "_AdditionalShadowmapSize",

            "_AdditionalShadowParams",
            "_AdditionalLightsWorldToShadow",

            "_ShadowBias",

        };

        // not in cgincludes but needed
        public static readonly HashSet<string> NONINCLUDED_UNITY_PROP_NAMES = new()
        {
            "unity_LightData"
        };
    }
}
