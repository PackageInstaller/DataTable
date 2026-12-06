using System;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovMapNameConfig
{
	public uint id;

	public uint regionId;

	public MGKNOFPIMFF nameType = MGKNOFPIMFF.Place;

	public string name;

	public Vector2 worldPosition;
}
