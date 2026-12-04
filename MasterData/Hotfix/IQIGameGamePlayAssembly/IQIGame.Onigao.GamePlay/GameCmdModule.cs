using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GameCmdModule : Singleton<GameCmdModule>, CNetGameCmd, INetClientModule
{
	private Dictionary<int, GmType> dicMainType = new Dictionary<int, GmType>();

	private List<int> listMainTypes = new List<int>();

	public static CNetGameCmd NetCore => Singleton<GameCmdModule>.Instance;

	private bool _isInitGmTypes { get; set; }

	public List<int> MainTypes
	{
		get
		{
			InitGmTypes();
			return listMainTypes;
		}
	}

	private GameCmdModule()
	{
	}

	public void InitModule()
	{
		InitGmTypes();
	}

	public void ClearModule()
	{
		dicMainType.Clear();
		listMainTypes.Clear();
	}

	ISession CNetGameCmd.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	private void InitGmTypes()
	{
		if (_isInitGmTypes)
		{
			return;
		}
		_isInitGmTypes = true;
		if (listMainTypes.Count > 0)
		{
			return;
		}
		Func<List<GmType>, int, bool> func = (List<GmType> list, int subType) =>
		{
			foreach (GmType item in list)
			{
				if (item.type == subType)
				{
					return true;
				}
			}
			return false;
		};
		foreach (CfgGmCmd data in TableCenter.gmCmd.DataList)
		{
			if (!dicMainType.TryGetValue(data.Type, out var value))
			{
				value = new GmType();
				value.type = data.Type;
				value.typeName = data.TypeName;
				value.subTypes = new List<GmType>();
				dicMainType.set_Item(data.Type, value);
				listMainTypes.Add(data.Type);
			}
			if (!func(value.subTypes, data.SubType))
			{
				value.subTypes.Add(new GmType
				{
					parentType = data.Type,
					type = data.SubType,
					typeName = data.SubTypeName
				});
			}
		}
	}

	public GmType GetMainGmType(int mainType)
	{
		if (!dicMainType.TryGetValue(mainType, out var value))
		{
			return null;
		}
		return value;
	}

	public void ShowPlayerGUID()
	{
		GameObject gameObject = GameObject.Find("/GameLaunch/FrameworkExt/Overlay/GUID");
		if (gameObject != null)
		{
			gameObject.SetActive(value: true);
			gameObject.GetComponentInChildren<ExText>().text = "UID:" + GameDataCenter.PlayerData.guid;
		}
	}
}
