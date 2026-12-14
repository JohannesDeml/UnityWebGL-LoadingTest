// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BuildScript.cs">
//   Copyright (c) 2023 Johannes Deml. All rights reserved.
// </copyright>
// <author>
//   Johannes Deml
//   public@deml.io
// </author>
// --------------------------------------------------------------------------------------------------------------------

namespace UnityBuilderAction
{
	/// <summary>
	/// Code optimization settings for the build, previous unity versions didn't have an enum exposed.
	/// Since Unity 6.0 there is the enum <see cref="UnityEditor.WebGL.WasmCodeOptimization"/>
	/// See also <see href="https://docs.unity.com/en-us/engine/6000.7/script-reference/unityeditor/webgl/wasmcodeoptimization" />
	/// </summary>
	enum CodeOptimizationWebGL
	{
		RuntimeSpeed = 0,
		RuntimeSpeedLTO = 1,
		DiskSize = 2,
		DiskSizeLTO = 3,
		BuildTimes = 4,
		DiskSizeMax = 5, // added in Unity 6.6
		DiskSizeMaxLTO = 6, // added in Unity 6.6
	}
}