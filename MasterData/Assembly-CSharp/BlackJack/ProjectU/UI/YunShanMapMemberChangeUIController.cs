using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapMemberChangeUIController : UIControllerBase
{
	private const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJJoinAndLeave.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/BottomGroup/FrameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamChangeText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public static YunShanMapMemberChangeUIController Create(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJJoinAndLeave.prefab"), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		YunShanMapMemberChangeUIController yunShanMapMemberChangeUIController = GameObjectUtility.AddControllerToGameObject<YunShanMapMemberChangeUIController>(gameObject);
		yunShanMapMemberChangeUIController.m_panelStateCtrl.SetToUIStateExtra("Close", true);
		return yunShanMapMemberChangeUIController;
	}

	public void UpdateView(int _1, bool _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		m_teamChangeText.text = string.Format(ConfigDataUtils._0024KGb(_1 ? StringTableId.StringTableId_YunShanJoinTeam : StringTableId.StringTableId_YunShanLeaveTeam), configDataCharacterInfo?.Name);
	}
}
