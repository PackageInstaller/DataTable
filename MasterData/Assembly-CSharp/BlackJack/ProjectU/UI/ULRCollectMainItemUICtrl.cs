using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectMainItemUICtrl : ActivityEntrySceneItemBaseController
{
	public ULRCollectSlotSetting m_slot;

	private ULRBoxInfo m_boxInfo;

	[AutoBind("./BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_ctrl;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_redMark;

	public bool IsUnlock { get; private set; }

	public void ShowItem(ULRCollectSlotSetting _1, ULRBoxInfo _1, bool _1 = true)
	{
		m_slot = _1;
		m_boxInfo = _1;
		IsUnlock = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	protected void OnClick()
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.ULR_Type_Click, m_slot.m_type, m_slot.P1);
	}

	private void ShowInternal()
	{
		m_text.text = ULRCollectUtils.GetNameByType(m_slot.m_type, m_boxInfo._0024uMb(), m_slot.P1);
		m_ctrl.SetToUIStateExtra(IsUnlock ? "Normal" : "Lock");
		m_redMark.SetActiveSafely(_1: false);
		if (m_slot.m_type == ULRBoxPosIndex.ULRBoxPosIndex_EntryBox)
		{
			m_redMark.SetActiveSafely(ULRCollectUtils.IsBoxRed(m_boxInfo.BoxConf.ID));
		}
	}
}
