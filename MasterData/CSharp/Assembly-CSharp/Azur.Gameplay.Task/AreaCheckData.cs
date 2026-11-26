using System;
using ProtoBuf;
using UnityEngine;

namespace Azur.Gameplay.Task;

[Serializable]
[ProtoContract]
public class AreaCheckData
{
	[ProtoMember(600001)]
	public int posX { get; set; }

	[ProtoMember(600002)]
	public int posY { get; set; }

	[ProtoMember(600003)]
	public int posZ { get; set; }

	public Vector3 vecPos => new Vector3((float)posX / 100f, (float)posY / 100f, (float)posZ / 100f);

	[ProtoMember(600004)]
	public int checkLength { get; set; }
}
