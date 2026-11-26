using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleDuelResultNotify : UIModule
{
	private const string IMG_WIN_PET_ICON = "img_winPetIcon";

	private const string IMG_LOSE_PET_ICON = "img_losePetIcon";

	private const string WIN_CIRCLE_COLOR = "winCircleColor";

	private const string WIN_RING_COLOR1 = "winRingColor1";

	private const string WIN_RING_COLOR2 = "winRingColor2";

	private const string WIN_BG_GLOW_COLOR = "winBgGlowColor";

	private const string LOSE_CIRCLE_COLOR = "loseCircleColor";

	private const string LOSE_RING_COLOR1 = "loseRingColor1";

	private const string LOSE_RING_COLOR2 = "loseRingColor2";

	private const string LOSE_BG_GLOW_COLOR = "loseBgGlowColor";

	private const string ICON_GLOW_COLOR = "iconGlowColor";

	private const string TXT_KILL_NOTIFY = "txt_killNotify";

	private const string MUTLI_KILL_FIRE_ACTIVE = "mutliKillFireActive";

	private LImageBinderWrap<string> m_imgWinPetIcon;

	private LImageBinderWrap<string> m_imgLosePetIcon;

	private LImageBinderWrapColor m_winCircleColor;

	private LImageBinderWrapColor m_winRingColor1;

	private LImageBinderWrapColor m_winRingColor2;

	private LImageBinderWrapColor m_winBgGlowColor;

	private LImageBinderWrapColor m_loseCircleColor;

	private LImageBinderWrapColor m_loseRingColor1;

	private LImageBinderWrapColor m_loseRingColor2;

	private LImageBinderWrapColor m_loseBgGlowColor;

	private LImageBinderWrapColor m_iconGlowColor;

	private LTextMeshProUGUIBinderWrap<string> m_txtKillNotify;

	private GameObjectBinderWrapBool m_mutliKillFireActive;

	private Color winColor;

	private Color loseColor;

	private Dictionary<int, int> continuousKillDescIds = new Dictionary<int, int>();

	private Dictionary<int, int> multiKillDescIds = new Dictionary<int, int>();

	private int multiKillRepeatDesc;

	private int shutDownDescId;

	private int multiKillStart;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgWinPetIcon = new LImageBinderWrap<string>("img_winPetIcon", bind);
		m_imgLosePetIcon = new LImageBinderWrap<string>("img_losePetIcon", bind);
		m_winCircleColor = new LImageBinderWrapColor("winCircleColor", bind);
		m_winRingColor1 = new LImageBinderWrapColor("winRingColor1", bind);
		m_winRingColor2 = new LImageBinderWrapColor("winRingColor2", bind);
		m_winBgGlowColor = new LImageBinderWrapColor("winBgGlowColor", bind);
		m_loseCircleColor = new LImageBinderWrapColor("loseCircleColor", bind);
		m_loseRingColor1 = new LImageBinderWrapColor("loseRingColor1", bind);
		m_loseRingColor2 = new LImageBinderWrapColor("loseRingColor2", bind);
		m_loseBgGlowColor = new LImageBinderWrapColor("loseBgGlowColor", bind);
		m_iconGlowColor = new LImageBinderWrapColor("iconGlowColor", bind);
		m_txtKillNotify = new LTextMeshProUGUIBinderWrap<string>("txt_killNotify", bind);
		m_mutliKillFireActive = new GameObjectBinderWrapBool("mutliKillFireActive", bind);
	}

	public override void Created()
	{
		ColorUtility.TryParseHtmlString("#4C9AFF", out winColor);
		ColorUtility.TryParseHtmlString("#FF5B5C", out loseColor);
		foreach (IReadOnlyList<int> item in TDGameExtend.listListVal(TDGameTable.GetData("KIBO_DUEL_CONTINUITY_KO_BROADCAST")))
		{
			int key = item.get_Item(0);
			int value = item.get_Item(1);
			continuousKillDescIds.set_Item(key, value);
		}
		foreach (IReadOnlyList<int> item2 in TDGameExtend.listListVal(TDGameTable.GetData("KIBO_DUEL_ACCUMULATE_KO_BROADCAST")))
		{
			int key2 = item2.get_Item(0);
			int value2 = item2.get_Item(1);
			multiKillDescIds.set_Item(key2, value2);
		}
		multiKillRepeatDesc = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_ACCUMULATE_KO_REPEAT_NUM"));
		shutDownDescId = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_ACCUMULATE_KO_OVER_BROADCAST"));
		multiKillStart = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_ACCUMULATE_KO_NUM"));
	}

	public void PlayResultNotify(PetDuelResultNotifyData data)
	{
		Color value = (data.isWin ? winColor : loseColor);
		Color value2 = (data.isWin ? loseColor : winColor);
		m_winCircleColor.Value = value;
		m_winRingColor1.Value = value;
		m_winRingColor2.Value = value;
		m_winBgGlowColor.Value = value;
		m_loseCircleColor.Value = value2;
		m_loseRingColor1.Value = value2;
		m_loseRingColor2.Value = value2;
		m_loseBgGlowColor.Value = value2;
		m_iconGlowColor.Value = value;
		string petIcon = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.player.petConfigId).GetPetIcon(PetIsSpecial((ulong)data.player.guid));
		string petIcon2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.enemy.petConfigId).GetPetIcon(PetIsSpecial((ulong)data.enemy.guid));
		if (data.isWin)
		{
			m_imgWinPetIcon.Value = petIcon;
			m_imgLosePetIcon.Value = petIcon2;
		}
		else
		{
			m_imgWinPetIcon.Value = petIcon2;
			m_imgLosePetIcon.Value = petIcon;
		}
		if ((data.isWin && data.player.entityType != EEntityType.KiBo) || (!data.isWin && data.enemy.entityType != EEntityType.KiBo))
		{
			m_txtKillNotify.Value = TDWordsTable.GetValue("ui_moduleDuelResultNotify");
		}
		else if (data.isShutDown && (data.multiNotifyState == KiboDuelMultiNotifyEnum.ShutDown || data.multiNotifyState == KiboDuelMultiNotifyEnum.None))
		{
			m_txtKillNotify.Value = TDBaseTable<TDKiboDuelKoTable, TDKiboDuelKo, int>.GetData(shutDownDescId).desc.value;
		}
		else if (continuousKillDescIds.ContainsKey(data.continuousKillCount))
		{
			string value3 = TDBaseTable<TDKiboDuelKoTable, TDKiboDuelKo, int>.GetData(continuousKillDescIds.get_Item(data.continuousKillCount)).desc.value;
			m_txtKillNotify.Value = value3;
		}
		else if (data.killCount >= multiKillStart)
		{
			string value4 = TDBaseTable<TDKiboDuelKoTable, TDKiboDuelKo, int>.GetData((!multiKillDescIds.ContainsKey(data.killCount)) ? multiKillRepeatDesc : multiKillDescIds.get_Item(data.killCount)).desc.value;
			m_txtKillNotify.Value = value4;
		}
		else if ((data.isWin && data.enemy.entityType != EEntityType.KiBo) || (!data.isWin && data.player.entityType != EEntityType.KiBo))
		{
			m_txtKillNotify.Value = TDWordsTable.GetValue("ui_moduleDuelDestroyTower");
		}
		else
		{
			m_txtKillNotify.Value = TDWordsTable.GetValue("ui_moduleDuelResultNotify");
		}
		m_mutliKillFireActive.Value = data.killCount >= multiKillStart;
	}

	private int PetIsSpecial(ulong guid)
	{
		if (guid != 0L)
		{
			PetData pet = StoreManager.GetStore<KiBoDuelStore>().GetPet(guid);
			if (pet != null)
			{
				return (int)pet.IsSpecialPet();
			}
		}
		return 0;
	}
}
