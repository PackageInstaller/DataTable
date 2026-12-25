using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampBookUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BookGroup/BookImage1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_book1Button;

	[AutoBind("./BookGroup/BookImage2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_book2Button;

	[AutoBind("./BookGroup/BookImage3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_book3Button;

	[AutoBind("./BookGroup/BookImage4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_book4Button;

	[AutoBind("./BookGroup/BookImage5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_book5Button;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./Book4ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_book4OpenEffect;

	[AutoBind("./BottomDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bottomDummy;

	[AutoBind("./BookGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bookGroup;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		SetSingleFuncBtn(m_book1Button, GameFunctionType.GameFunctionType_Diary);
		SetSingleFuncBtn(m_book2Button, GameFunctionType.GameFunctionType_BambooRoom);
		SetSingleFuncBtn(m_book3Button, GameFunctionType.GameFunctionType_ShareBook);
		m_book4Button.SetActiveSafely(p2: false);
		SetSingleFuncBtn(m_book5Button, GameFunctionType.GameFunctionType_Atlas);
	}

	public void UpdateRedPoint()
	{
		RedPointComponent[] componentsInChildren = m_bookGroup.GetComponentsInChildren<RedPointComponent>(includeInactive: true);
		if (componentsInChildren != null)
		{
			RedPointComponent[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]._0024nPb();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bookGroup.SetToUIStateExtra("2Book");
	}

	private void SetSingleFuncBtn(Button p1, GameFunctionType p2)
	{
		bool p3 = m_playerContext.GamePlayer._0024TJD(p2);
		p1.SetActiveSafely(p3);
	}

	public CommonUIStateEffectProcess GetYiJianLuOpenEffectUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_book4OpenEffect, "Book4OpenShow", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
