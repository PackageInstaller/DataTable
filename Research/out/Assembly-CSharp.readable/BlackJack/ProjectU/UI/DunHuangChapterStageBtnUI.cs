using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DunHuangChapterStageBtnUI : UIControllerBase
{
	public enum ButtonState
	{
		None,
		Lock,
		Unselected,
		Selected
	}

	private ButtonState m_currState;

	private readonly string m_animStatePostSelected = "hehua_1";

	private readonly string m_animStateSelected = "hehua_2";

	private readonly string m_animStateUnselected = "hehua_4";

	private readonly string m_animStateLocked = "hehua_3";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_uiState;

	[AutoBind("./ui_icon_hehua_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_uiSpineActor;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./RepeatLabel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_repeatLabel;

	public ButtonEx m_btn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn = GetComponent<ButtonEx>();
	}

	public void Show()
	{
	}

	public void SetSelect(bool p1)
	{
		if (m_currState == ButtonState.Lock)
		{
			return;
		}
		if (p1 && m_currState != ButtonState.Selected)
		{
			m_currState = ButtonState.Selected;
			m_uiState.SetToUIStateExtra("Select");
			m_uiSpineActor.Init();
			m_uiSpineActor.Play(m_animStateSelected, 0f, p3: false, () =>
			{
				if (m_currState == ButtonState.Selected)
				{
					m_uiSpineActor.Play(m_animStatePostSelected, 0f, p3: true);
				}
			});
		}
		else if (!p1 && m_currState != ButtonState.Unselected)
		{
			m_currState = ButtonState.Unselected;
			m_uiState.SetToUIStateExtra("Normal");
			m_uiSpineActor.Init();
			m_uiSpineActor.Play(m_animStateUnselected, 0f, p3: true);
		}
	}

	public void RefreshUI(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataUnrealSeaInfo.NameStrKey);
		ILBOperationalActivityBase activityInfo = DunHuangHelper.GetActivityInfo();
		int p2 = 0;
		bool flag = activityInfo != null && GameStaticVar.gamePlayer._0024Rae(activityInfo._0024eke(), p1, out p2);
		bool flag2 = GameStaticVar.gamePlayer._0024Qae(p1);
		m_uiSpineActor.Init();
		m_uiSpineActor.Play(flag ? m_animStateUnselected : m_animStateLocked, 0f, p3: true);
		m_uiState.SetToUIStateExtra(flag ? "Normal" : "Lock", p2: true);
		m_currState = ((!flag) ? ButtonState.Lock : ButtonState.Unselected);
		bool flag3 = GreenSnakeUtils.IsSectionNodeHasRepeat(configDataUnrealSeaInfo);
		m_repeatLabel.SetActiveSafely(flag3 & flag2);
	}
}
