using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.SortFilter.Providers;

public class PetSortValueProvider : ISortValueProvider
{
	private PetStore m_PetStore => StoreManager.GetStore<PetStore>();

	public SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid)
	{
		PetData petData = null;
		if (guid != 0L)
		{
			petData = m_PetStore.GetPet((ulong)guid);
		}
		switch (sortParaType)
		{
		case 2:
			return SortValue.FromInt(petData?.lv ?? 0);
		case 4:
			return SortValue.FromInt(itemId);
		case 5:
			return SortValue.FromLong(guid);
		case 9:
			return SortValue.FromInt((int)(petData?.satietyVal ?? 0));
		case 10:
			return SortValue.FromFloat(AzurWorld.mountMgr.GetMountSpeed((ulong)guid, -1f));
		case 11:
			return SortValue.FromFloat(AzurWorld.mountMgr.GetMountSpeed((ulong)guid, 1f));
		case 12:
			return SortValue.FromInt((int)(petData?.roulettePos ?? 0));
		case 13:
			return SortValue.FromInt((petData != null && petData.roulettePos != 0) ? 1 : 0);
		case 17:
			return SortValue.FromInt(AzurWorld.mountMgr.GetIsMountUnlock((ulong)guid).Item1 ? 1 : 0);
		case 18:
			return SortValue.FromInt(StoreManager.GetStore<PetStore>().GetPetGradeNew((ulong)guid).Item1);
		case 19:
		{
			int num = LuaShitManager.FormationManager.DoFunc<int>("getFocusIndex");
			int formationType = LuaShitManager.FormationManager.DoFunc<int>("getRuntimeFormationType");
			int formationIndex = LuaShitManager.FormationManager.DoFunc<int>("getRuntimeFormationIndex");
			int petPlaceInTeamLua = AzurWorld.formationMgr.GetPetPlaceInTeamLua((uint)formationType, (uint)formationIndex, (ulong)guid);
			return SortValue.FromInt((num == petPlaceInTeamLua) ? 1 : 0);
		}
		case 20:
		{
			int v = 0;
			PetState gamePlayStatus = petData.GetGamePlayStatus();
			if (gamePlayStatus == PetState.PetWorking || gamePlayStatus == PetState.PetResting || gamePlayStatus == PetState.PetHub)
			{
				v = 1;
			}
			if (gamePlayStatus == PetState.PetHero)
			{
				v = 2;
			}
			if (gamePlayStatus == PetState.PetNormal)
			{
				v = 3;
			}
			return SortValue.FromInt(v);
		}
		default:
			MJLog.LogError("排序参数类型{0}在宠物代码未补充，优先找策划确认是否配置正确并找程序接入了", sortParaType, ELogModule.SortFilter);
			return SortValue.FromInt(0);
		}
	}
}
