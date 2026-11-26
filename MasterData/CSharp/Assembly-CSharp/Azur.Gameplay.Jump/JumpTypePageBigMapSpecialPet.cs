using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypePageBigMapSpecialPet : JumpTypeBase
{
	private const string PAGE_BIG_MAP_NAME = "pageBigMap";

	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.PageBigMap_SpecialPet;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		Vector3 pos;
		if (extraParam is JumpParamLuaShit jumpParamLuaShit)
		{
			LuaTable luaTable = jumpParamLuaShit.luaTable.SafeGet<LuaTable>("args");
			LuaTable luaTable2 = luaTable.SafeGet<int, LuaTable>(1);
			if (luaTable2 != null)
			{
				num = luaTable2.SafeGet<uint>("attr_id");
			}
			LuaTable luaTable3 = luaTable.SafeGet<int, LuaTable>(2);
			if (luaTable3 != null)
			{
				num2 = luaTable3.SafeGet<uint>("attr_id");
			}
			LuaTable luaTable4 = luaTable.SafeGet<int, LuaTable>(3);
			if (luaTable4 != null)
			{
				num3 = luaTable4.SafeGet<uint>("attr_id");
			}
			LuaTable luaTable5 = luaTable.SafeGet<int, LuaTable>(5);
			if (luaTable5 != null)
			{
				num4 = luaTable5.SafeGet<uint>("attr_id");
			}
			pos = luaTable.SafeGet<Vector3>("pos");
		}
		else
		{
			if (!(extraParam is JumpParamSpecialPet jumpParamSpecialPet))
			{
				MJLog.LogError("跳转, 特殊奇波跳转参数解析错误: {0}", extraParam);
				return false;
			}
			num = jumpParamSpecialPet.mapId;
			num2 = jumpParamSpecialPet.objId;
			num3 = jumpParamSpecialPet.expireTime;
			num4 = jumpParamSpecialPet.specialType;
			pos = jumpParamSpecialPet.pos;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		if (store == null)
		{
			return false;
		}
		bool flag = store.hasSpecialMonster(num, num2, num4);
		bool flag2 = num3 == 0 || TimeUtility.NowServer >= (double)num3;
		if (!flag && flag2)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_special_pet_disappear");
			return false;
		}
		if (!store.HasSpecialMonsterNew(num, num2, num4))
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_pami_postoffice_text_01");
			return false;
		}
		if (!flag2)
		{
			store.UpsertSpecialMonsterFromMail(num, num2, num4, num3, pos);
		}
		int curSceneAreaListFirstId = TDWorldAreaTable.GetCurSceneAreaListFirstId((int)num);
		PageBigMapOptions.SpecialParams specialParams = new PageBigMapOptions.SpecialParams
		{
			map_id = (int)num,
			obj_id = (int)num2,
			special_type = (int)num4,
			pos = pos
		};
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		pageBigMapOptions.areaId = curSceneAreaListFirstId;
		pageBigMapOptions.specialParams = specialParams;
		UIManager.Open("pageBigMap", pageBigMapOptions);
		return true;
	}
}
