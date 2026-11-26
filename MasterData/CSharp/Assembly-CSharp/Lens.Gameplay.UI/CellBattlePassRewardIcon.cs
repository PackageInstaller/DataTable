using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellBattlePassRewardIcon : UIModule
{
	protected const string IMG_ICON = "imgIcon";

	protected const string TXT_NUM = "txtNum";

	protected const string ON_CLICK = "onClick";

	protected const string ACTIVE_NORMAL_GAINABLE = "activeNormalGainable";

	protected const string ACTIVE_NORMAL = "activeNormal";

	protected const string IMG_QUALITY = "imgQuality";

	protected const string ACTIVE_SPECIAL = "activeSpecial";

	protected const string ACTIVE_SPECIAL_GAINABLE = "activeSpecialGainable";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeNormalGainable;

	protected GameObjectBinderWrapBool m_activeNormal;

	protected LImageBinderWrap<string> m_imgQuality;

	protected GameObjectBinderWrapBool m_activeSpecial;

	protected GameObjectBinderWrapBool m_activeSpecialGainable;

	protected const string BTN_CELL = "btnCell";

	protected LButton m_btnCell;

	private readonly string qualityPath = "UI/Icon/BattlePass/tex_battlepass_dec_star_0{0}.png";

	private int cacheItemType;

	private int cacheItemId;

	private bool cacheIsSpecial;

	private bool cacheIsPremium;

	private Action<bool, int, int> clickCB;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnCell = bind.GetComponent<LButton>("btnCell");
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_activeNormalGainable = new GameObjectBinderWrapBool("activeNormalGainable", bind);
		m_activeNormal = new GameObjectBinderWrapBool("activeNormal", bind);
		m_imgQuality = new LImageBinderWrap<string>("imgQuality", bind);
		m_activeSpecial = new GameObjectBinderWrapBool("activeSpecial", bind);
		m_activeSpecialGainable = new GameObjectBinderWrapBool("activeSpecialGainable", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickIcon;
	}

	public void UpdateState(bool isGainable, bool hasGained)
	{
		m_btnCell.interactable = !hasGained;
		m_activeNormal.Value = !cacheIsSpecial && !isGainable;
		m_activeNormalGainable.Value = !cacheIsSpecial & isGainable;
		m_activeSpecial.Value = cacheIsSpecial && !isGainable;
		m_activeSpecialGainable.Value = cacheIsSpecial & isGainable;
	}

	public void SetData(int type, int itemId, int num, bool isSpecial, bool isPremium, Action<bool, int, int> clickCallback)
	{
		cacheItemType = type;
		cacheItemId = itemId;
		cacheIsSpecial = isSpecial;
		cacheIsPremium = isPremium;
		clickCB = clickCallback;
		string rewardIcon = store.GetRewardIcon(type, itemId);
		if (rewardIcon != null)
		{
			m_imgIcon.Value = rewardIcon;
		}
		m_txtNum.Value = $"{num}";
		int rewardQuality = store.GetRewardQuality(type, itemId);
		m_imgQuality.Value = StringTool.Format(qualityPath, rewardQuality);
	}

	private void OnClickIcon()
	{
		clickCB?.Invoke(cacheIsPremium, cacheItemType, cacheItemId);
	}
}
