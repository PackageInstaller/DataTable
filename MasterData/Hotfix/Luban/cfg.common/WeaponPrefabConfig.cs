using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponPrefabConfig : BeanBase
{
	public readonly int Id;

	public readonly RoleWeaponName NameEnum;

	public readonly bool HasStandalonePrefab;

	public readonly string BattlePrefabModelPath;

	public readonly string LobbyPrefabModelPath;

	public readonly List<string> BattleMaterialsPath;

	public readonly List<string> LobbyMaterialsPath;

	public readonly string SecondaryBattlePrefabModelPath;

	public readonly string SecondaryLobbyPrefabModelPath;

	public readonly List<string> SecondaryBattleMaterialsPath;

	public readonly List<string> SecondaryLobbyMaterialsPath;

	public const int __ID__ = 1189676837;

	public WeaponPrefabConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		NameEnum = (RoleWeaponName)_buf.ReadInt();
		HasStandalonePrefab = _buf.ReadBool();
		BattlePrefabModelPath = _buf.ReadString();
		LobbyPrefabModelPath = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BattleMaterialsPath = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			BattleMaterialsPath.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		LobbyMaterialsPath = new List<string>(num2);
		for (int j = 0; j < num2; j++)
		{
			string item2 = _buf.ReadString();
			LobbyMaterialsPath.Add(item2);
		}
		SecondaryBattlePrefabModelPath = _buf.ReadString();
		SecondaryLobbyPrefabModelPath = _buf.ReadString();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		SecondaryBattleMaterialsPath = new List<string>(num3);
		for (int k = 0; k < num3; k++)
		{
			string item3 = _buf.ReadString();
			SecondaryBattleMaterialsPath.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		SecondaryLobbyMaterialsPath = new List<string>(num4);
		for (int l = 0; l < num4; l++)
		{
			string item4 = _buf.ReadString();
			SecondaryLobbyMaterialsPath.Add(item4);
		}
	}

	public static WeaponPrefabConfig DeserializeWeaponPrefabConfig(ByteBuf _buf)
	{
		return new WeaponPrefabConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1189676837;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",nameEnum:" + NameEnum.ToString() + ",hasStandalonePrefab:" + HasStandalonePrefab + ",battlePrefabModelPath:" + BattlePrefabModelPath + ",lobbyPrefabModelPath:" + LobbyPrefabModelPath + ",battleMaterialsPath:" + StringUtil.CollectionToString(BattleMaterialsPath) + ",lobbyMaterialsPath:" + StringUtil.CollectionToString(LobbyMaterialsPath) + ",secondaryBattlePrefabModelPath:" + SecondaryBattlePrefabModelPath + ",secondaryLobbyPrefabModelPath:" + SecondaryLobbyPrefabModelPath + ",secondaryBattleMaterialsPath:" + StringUtil.CollectionToString(SecondaryBattleMaterialsPath) + ",secondaryLobbyMaterialsPath:" + StringUtil.CollectionToString(SecondaryLobbyMaterialsPath) + ",}";
	}
}
