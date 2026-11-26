using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using LitJson;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModStore : BaseStore
{
	private string PRESET_URL_NAME = "presetHead";

	public Dictionary<int, PlayerWardrobeData> fPresetWardrobeInfos = new Dictionary<int, PlayerWardrobeData>();

	public Dictionary<int, PlayerWardrobeData> mresetWardrobeInfos = new Dictionary<int, PlayerWardrobeData>();

	private Dictionary<int, Dictionary<int, PresetClothColorData>> fPresetClothesInfos = new Dictionary<int, Dictionary<int, PresetClothColorData>>();

	private Dictionary<int, Dictionary<int, PresetClothColorData>> mPresetClothesInfos = new Dictionary<int, Dictionary<int, PresetClothColorData>>();

	public void SyncPlayerPresetWardrobeInfos(int errCode, PresetWardrobeInfo wInfo)
	{
		if (errCode <= 0 && wInfo != null)
		{
			List<WardrobeInfo> infoLists = wInfo.infoLists;
			SetPresetWardrobeInfos(infoLists);
		}
	}

	public void SyncPlayerPresetClothesInfos(int errCode, PresetClothesInfo cInfo)
	{
		if (errCode <= 0 && cInfo != null)
		{
			SetPresetClothesInfos(cInfo.infoLists);
		}
	}

	public void ReqUploadPresetWardrobeInfo(WardrobeInfo wInfo, Action<int> callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoPresetWardrobeReq, wInfo, (int errCode, object resData) =>
		{
			callback?.Invoke(errCode);
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue((errCode == 0) ? "avatar_preset_save_success_notice" : "notice_pageStandeePreview"));
		});
	}

	public void ReqUploadPresetClothesInfo(ClothesInfo cInfo, Action<int> callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoPresetClothesInfoReq, cInfo, (int errCode, object resData) =>
		{
			callback?.Invoke(errCode);
		});
	}

	public void ReqUpdatePlayerWardrobeData(WardrobeInfo wInfo, Action<int, bool> callback)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoPinchFaceDataUp, wInfo, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				LuaShitManager.PhotoManager.DoAction("checkHeadTex");
				callback?.Invoke(errorCode, arg2: true);
			}
			else
			{
				string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(errorCode);
				AzurWorld.FlymsgManager.ShowNormalMsg(nameByErrCode);
				callback?.Invoke(errorCode, arg2: false);
			}
		});
	}

	public string GetHeadTexFilePath(string name)
	{
		string text = "";
		string[] array = name.Split('_');
		if (array.Length >= 2)
		{
			text = Application.persistentDataPath + "/photo/head/" + array[1];
		}
		return text + "/" + name + ".png";
	}

	public WardrobeInfo GetCaptureInfo(AvatarData avatarData, Dictionary<string, string> urlData, string presetUrl, int presetId = 0)
	{
		WardrobeInfo wardrobeInfo = ProtoFactory.Get<WardrobeInfo>();
		wardrobeInfo.complexion = (uint)avatarData.Complexion;
		wardrobeInfo.sex = (uint)avatarData.Sex;
		wardrobeInfo.present = (uint)presetId;
		foreach (KeyValuePair<int, PlayerModPartData> item in avatarData.PartInfoDict)
		{
			PartInfo partInfo = ProtoFactory.Get<PartInfo>();
			partInfo.type = (uint)item.Key;
			partInfo.id = (uint)item.Value.id;
			partInfo.colorFormularIds = item.Value.GetColorFormulaIds().ToArray();
			item.Value.WriteColorsToPartInfo(partInfo);
			wardrobeInfo.parts.Add(partInfo);
		}
		for (int i = 0; i < urlData.Count; i++)
		{
			AvatarPair avatarPair = ProtoFactory.Get<AvatarPair>();
			avatarPair.avatarType = urlData.Keys.ElementAt(i);
			avatarPair.avatarUrl = urlData.get_Item(urlData.Keys.ElementAt(i));
			wardrobeInfo.avatars.Add(avatarPair);
		}
		if (presetUrl != "")
		{
			AvatarPair avatarPair2 = ProtoFactory.Get<AvatarPair>();
			avatarPair2.avatarType = PRESET_URL_NAME;
			avatarPair2.avatarUrl = presetUrl;
			wardrobeInfo.avatars.Add(avatarPair2);
		}
		return wardrobeInfo;
	}

	public WardrobeInfo GetNewWardrobeInfo(WardrobeInfo oriWardrobeInfo)
	{
		WardrobeInfo wardrobeInfo = ProtoFactory.Get<WardrobeInfo>();
		wardrobeInfo.complexion = oriWardrobeInfo.complexion;
		wardrobeInfo.sex = oriWardrobeInfo.sex;
		wardrobeInfo.present = oriWardrobeInfo.present;
		wardrobeInfo.avatars.AddRange(oriWardrobeInfo.avatars);
		wardrobeInfo.parts.AddRange(oriWardrobeInfo.parts);
		return wardrobeInfo;
	}

	public static void TrySendStatisticPointRoleFaceRcmd(AvatarData avatarData)
	{
		if (avatarData == null)
		{
			return;
		}
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (KeyValuePair<int, List<int>> item in avatarData.ClothesDict)
		{
			if (item.Key != 1)
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("clothing_item_id", (object)item2);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
				int num = 0;
				int value2;
				if (avatarData.ClothesColorFormula.TryGetValue(item2, out var value) && value.Count > 0 && value.get_Item(0) > 0)
				{
					num = value.get_Item(0);
				}
				else if (avatarData.Clothes2PresetId.TryGetValue(item2, out value2) && value2 > 0)
				{
					num = value2;
				}
				dictionary3.set_Item("color_id", (object)num);
				dictionary3.set_Item("is_rcmd", (object)((num > 0) ? 1 : 0));
				dictionary2.set_Item("cloth_color_detail", (object)dictionary3);
				Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
				int num2 = 0;
				if (avatarData.PartInfoDict.TryGetValue(6, out var value3))
				{
					IReadOnlyList<uint> colorFormulaIds = value3.GetColorFormulaIds();
					num2 = (int)((colorFormulaIds != null && colorFormulaIds.Count > 0) ? colorFormulaIds.get_Item(0) : 0);
				}
				dictionary4.set_Item("color_id", (object)num2);
				dictionary4.set_Item("is_rcmd", (object)((num2 > 0) ? 1 : 0));
				dictionary2.set_Item("hair_color_detail", (object)dictionary4);
				Dictionary<string, object> dictionary5 = new Dictionary<string, object>();
				Dictionary<string, object> dictionary6 = new Dictionary<string, object>();
				int num3 = 0;
				int num4 = 0;
				if (avatarData.PartInfoDict.TryGetValue(3, out var value4))
				{
					IReadOnlyList<uint> colorFormulaIds2 = value4.GetColorFormulaIds();
					if (colorFormulaIds2.Count > 1)
					{
						num3 = (int)((colorFormulaIds2 != null && colorFormulaIds2.Count > 0) ? colorFormulaIds2.get_Item(0) : 0);
						num4 = (int)((colorFormulaIds2 != null && colorFormulaIds2.Count > 0) ? colorFormulaIds2.get_Item(1) : 0);
					}
				}
				dictionary5.set_Item("color_id", (object)num3);
				dictionary5.set_Item("is_rcmd", (object)((num3 > 0) ? 1 : 0));
				dictionary6.set_Item("color_id", (object)num4);
				dictionary6.set_Item("is_rcmd", (object)((num4 > 0) ? 1 : 0));
				dictionary2.set_Item("eyel_color_detail", (object)dictionary5);
				dictionary2.set_Item("eyer_color_detail", (object)dictionary6);
				dictionary.set_Item("color_detail", (object)dictionary2);
				Dictionary<string, object> dictionary7 = new Dictionary<string, object>();
				int num5 = 0;
				ClothesControl.SStockingInfo silkValue = avatarData.GetSilkValue(item2);
				if (silkValue.bUse)
				{
					num5 = silkValue.configId;
				}
				dictionary7.set_Item("stocking_id", (object)num5);
				dictionary7.set_Item("is_rcmd", (object)((num5 > 0) ? 1 : 0));
				dictionary.set_Item("sock_detail", (object)dictionary7);
				list.Add(dictionary);
			}
		}
		string text = JsonMapper.ToJson(list);
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERoleFaceRcmd, VarList.Get() < text);
	}

	public void SetPresetWardrobeInfos(List<WardrobeInfo> wardrobeInfos)
	{
		foreach (WardrobeInfo wardrobeInfo in wardrobeInfos)
		{
			PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
			playerWardrobeData.Populate(wardrobeInfo);
			if (playerWardrobeData.sex == 1)
			{
				mresetWardrobeInfos.set_Item(playerWardrobeData.presetId, playerWardrobeData);
			}
			else
			{
				fPresetWardrobeInfos.set_Item(playerWardrobeData.presetId, playerWardrobeData);
			}
		}
	}

	public IReadOnlyDictionary<int, PlayerWardrobeData> GetPresetWardrobeInfosBySex(int sex)
	{
		return sex switch
		{
			1 => (IReadOnlyDictionary<int, PlayerWardrobeData>)mresetWardrobeInfos, 
			2 => fPresetWardrobeInfos, 
			_ => null, 
		};
	}

	public int GetFirstEmptyPresetIdBySex(int sex)
	{
		Dictionary<int, PlayerWardrobeData> dictionary = ((sex == 1) ? mresetWardrobeInfos : fPresetWardrobeInfos);
		for (int i = 1; i <= 3; i++)
		{
			if (!dictionary.TryGetValue(i, out var _))
			{
				return i;
			}
		}
		return -1;
	}

	public void SetPresetClothesInfos(List<ClothesInfo> clothesInfos)
	{
		foreach (ClothesInfo clothesInfo in clothesInfos)
		{
			int present = (int)clothesInfo.present;
			int clothesid = (int)clothesInfo.clothesid;
			foreach (PartInfo part in clothesInfo.parts)
			{
				if (part.type != 1)
				{
					continue;
				}
				PresetClothColorData value = new PresetClothColorData
				{
					clothId = clothesid,
					colors = part.colors.Select((ColorPair cp) => (index: cp.index, colorId: cp.colorId)).ToList()
				};
				if (clothesInfo.sex == 1)
				{
					if (!mPresetClothesInfos.ContainsKey(clothesid))
					{
						mPresetClothesInfos.set_Item(clothesid, new Dictionary<int, PresetClothColorData>());
					}
					mPresetClothesInfos.get_Item(clothesid).set_Item(present, value);
				}
				else
				{
					if (!fPresetClothesInfos.ContainsKey(clothesid))
					{
						fPresetClothesInfos.set_Item(clothesid, new Dictionary<int, PresetClothColorData>());
					}
					fPresetClothesInfos.get_Item(clothesid).set_Item(present, value);
				}
				break;
			}
		}
	}

	public IReadOnlyDictionary<int, PresetClothColorData> GetPresetClothesInfosBySex(int sex, int clothId)
	{
		if (sex == 1 && mPresetClothesInfos.TryGetValue(clothId, out var value))
		{
			return value;
		}
		if (sex == 2 && fPresetClothesInfos.TryGetValue(clothId, out var value2))
		{
			return value2;
		}
		return new Dictionary<int, PresetClothColorData>();
	}

	public void ClearCache()
	{
		mresetWardrobeInfos.Clear();
		fPresetWardrobeInfos.Clear();
		mPresetClothesInfos.Clear();
		fPresetClothesInfos.Clear();
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		ClearCache();
	}

	public static List<string> GetPresetColorStrs(int clothId, PresetClothColorData data)
	{
		if (data.clothId == clothId && data.colors != null && data.colors.Count > 0)
		{
			return data.colors.Select(((uint index, uint colorId) pair) => AvatarManager.ColorIntToString((int)pair.colorId)).ToList();
		}
		return new List<string>();
	}
}
