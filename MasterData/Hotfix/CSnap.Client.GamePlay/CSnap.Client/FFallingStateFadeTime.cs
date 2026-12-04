using System;

namespace CSnap.Client;

[Serializable]
public struct FFallingStateFadeTime
{
	public float Falling_Idle_InTime;

	public float Land_JumpStart_InTime;

	public float Land_Sprint_InTime;

	public float Land_Walk_InTime;
}
