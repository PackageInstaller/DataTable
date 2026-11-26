using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellBattlePassOpenShowSoulEssence : UIModule
{
	protected const string IMG_TEMP = "imgTemp";

	protected const string ON_CLICK = "onClick";

	protected LImageBinderWrap<string> m_imgTemp;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected const string ANIM_PRESS = "animPress";

	protected const string BTN_ITEM = "btnItem";

	protected Animation m_animPress;

	protected LButton m_btnItem;

	private int m_cacheSoulEssenceId;

	private Action<double, int> m_btnClickCB;

	private Func<bool> m_checkAbletToShowSfx;

	private double m_ptrDownTime;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_animPress = bind.GetComponent<Animation>("animPress");
		m_btnItem = bind.GetComponent<LButton>("btnItem");
		m_imgTemp = new LImageBinderWrap<string>("imgTemp", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
		m_btnItem.onDown.AddListener(OnPointerDown);
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		m_btnItem.onDown.RemoveListener(OnPointerDown);
		base.Destroy();
	}

	public void SetData(int soulEssenceId, Action<double, int> btnClickCB, Func<bool> checkAbleToShowSfx)
	{
		m_cacheSoulEssenceId = soulEssenceId;
		m_btnClickCB = btnClickCB;
		m_checkAbletToShowSfx = checkAbleToShowSfx;
		TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceId);
		string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
		m_imgTemp.Value = avatarTexture;
	}

	private void OnPointerDown()
	{
		m_ptrDownTime = TimeUtility.NowMS;
		bool flag = false;
		if (m_checkAbletToShowSfx != null)
		{
			flag = m_checkAbletToShowSfx();
		}
		if (flag)
		{
			m_animPress.Play("anim_battlepass_openshow_soulessence_click");
		}
	}

	public void OnClick()
	{
		if (m_cacheSoulEssenceId != 0 && m_btnClickCB != null)
		{
			m_btnClickCB(m_ptrDownTime, m_cacheSoulEssenceId);
		}
	}
}
