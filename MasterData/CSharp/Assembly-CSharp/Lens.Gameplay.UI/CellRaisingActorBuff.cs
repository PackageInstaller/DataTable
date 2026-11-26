using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI;

public class CellRaisingActorBuff : UIModule
{
	private const string IMG_BG = "img_bg";

	private const string IMG_ICON = "img_icon";

	private const string TXT_LEFT_DAY = "txt_leftDay";

	private LImageBinderWrap<string> m_imgBg;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtLeftDay;

	private int _buffId;

	private int _index;

	private Action<int> onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtLeftDay = new LTextMeshProUGUIBinderWrap<string>("txt_leftDay", bind);
	}

	public override void Created()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnBuffChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnBuffChange);
	}

	public void Init(int id, int index)
	{
		_buffId = id;
		_index = index;
		RefreshShow();
	}

	private void OnBuffChange(EScenarioEvent id, VarList args)
	{
		RefreshShow();
	}

	private void RefreshShow()
	{
		if (AzurWorld.scenarioManager.RuntimeData.TryGetGrowUpStatus(_index, out var growUpStatus))
		{
			m_txtLeftDay.Value = growUpStatus.curDurationTime.ToString();
		}
	}

	public void SetClickCallback(Action<int> showBuffTip)
	{
		onClick = showBuffTip;
	}

	private void OnBtnClickHandle()
	{
		onClick?.Invoke(_buffId);
	}
}
