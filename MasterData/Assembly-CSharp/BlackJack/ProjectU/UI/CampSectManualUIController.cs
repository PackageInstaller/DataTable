using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CampSectManualUIController : UIControllerBase
{
	private ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private CliqueCatalogueUICtrl m_CatalogueUICtrl;

	private CliqueSecretUICtrl m_SecretUICtrl;

	public CliqueRewardCtrl m_RwdUICtrl;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueCatalogueUICtrlObj;

	[AutoBind("./RewardUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_RwdUICtrlObj;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BottomDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomDummy;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplain;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<CliqueCatalogueUICtrl>(m_CliqueCatalogueUICtrlObj);
		m_CatalogueUICtrl.SetRootControl(this);
		Transform transform = base.transform.Find("SecretUIPrefab");
		if (transform == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SecretUIPrefab"), base.transform);
			transform = gameObject.transform;
			gameObject.name = "SecretUIPrefab";
		}
		m_SecretUICtrl = GameObjectUtility.AddControllerToGameObject<CliqueSecretUICtrl>(transform.gameObject);
		m_SecretUICtrl.SetActiveSafely(p2: false);
		m_SecretUICtrl.SetButtonClickListener("m_btnClose", CloseSecretUI);
		m_SecretUICtrl.SetButtonClickListener("m_btnBack", CloseSecretUI);
		m_RwdUICtrl = GameObjectUtility.AddControllerToGameObject<CliqueRewardCtrl>(m_RwdUICtrlObj);
	}

	public void ShowCliqueList(int p1 = 0)
	{
		if (m_SecretUICtrl != null)
		{
			m_SecretUICtrl.SetActiveSafely(p2: false);
		}
		m_CatalogueUICtrl.Show(p1);
	}

	public void ShowCliqueSecret(ConfigDataCliqueManual p1)
	{
		if (m_SecretUICtrl != null)
		{
			m_SecretUICtrl.Show(p1);
		}
	}

	private void CloseSecretUI(UIControllerBase p1)
	{
		m_SecretUICtrl.Hide();
		if (m_CatalogueUICtrl != null)
		{
			m_CatalogueUICtrl.UpdateRedPoint();
		}
	}

	public void UpdateState()
	{
		if (m_CatalogueUICtrl != null)
		{
			m_CatalogueUICtrl.UpdateState();
		}
	}
}
