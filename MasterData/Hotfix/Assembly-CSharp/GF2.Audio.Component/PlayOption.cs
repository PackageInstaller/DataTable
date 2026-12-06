using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace GF2.Audio.Component;

[Serializable]
public struct PlayOption
{
	public int AudioId;

	public DKDBOKEGBKB ShowStyle;

	[HideInInspector]
	public FENPJDODHPM PlayOnEnable;

	public FENPJDODHPM StopOnDisable;

	public float delayTime;

	[FormerlySerializedAs("HowToPlay")]
	public HCJBCKHMBFB whenToPlay;

	[NonSerialized]
	public CBHBABBBDFO audioComponentType;
}
