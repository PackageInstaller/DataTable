using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.XGameplay;

public sealed class WeaponDataConfig : BeanBase
{
	public readonly int Id;

	public readonly int WeaponType;

	public readonly string WeaponModel;

	public readonly string WeaponConfigName;

	public readonly List<string> LobbyPrefabR;

	public readonly List<string> LobbyPrefabL;

	public readonly Dictionary<int, string> LobbyNormalVFXR;

	public readonly Dictionary<int, string> LobbyNormalVFXL;

	public const int __ID__ = 82903096;

	public WeaponDataConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		WeaponType = _buf.ReadInt();
		WeaponModel = _buf.ReadString();
		WeaponConfigName = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LobbyPrefabR = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			LobbyPrefabR.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		LobbyPrefabL = new List<string>(num2);
		for (int j = 0; j < num2; j++)
		{
			string item2 = _buf.ReadString();
			LobbyPrefabL.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		LobbyNormalVFXR = new Dictionary<int, string>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key = _buf.ReadInt();
			string value = _buf.ReadString();
			LobbyNormalVFXR.Add(key, value);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		LobbyNormalVFXL = new Dictionary<int, string>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key2 = _buf.ReadInt();
			string value2 = _buf.ReadString();
			LobbyNormalVFXL.Add(key2, value2);
		}
	}

	public static WeaponDataConfig DeserializeWeaponDataConfig(ByteBuf _buf)
	{
		return new WeaponDataConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 82903096;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",weaponType:" + WeaponType + ",WeaponModel:" + WeaponModel + ",weaponConfigName:" + WeaponConfigName + ",LobbyPrefabR:" + StringUtil.CollectionToString(LobbyPrefabR) + ",LobbyPrefabL:" + StringUtil.CollectionToString(LobbyPrefabL) + ",LobbyNormalVFXR:" + StringUtil.CollectionToString(LobbyNormalVFXR) + ",LobbyNormalVFXL:" + StringUtil.CollectionToString(LobbyNormalVFXL) + ",}";
	}
}
