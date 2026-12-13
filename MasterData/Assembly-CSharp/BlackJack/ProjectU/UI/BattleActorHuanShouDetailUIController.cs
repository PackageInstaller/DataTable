using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorHuanShouDetailUIController : BattleActorDetailUIController
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastActorDetailUIPrefab.prefab";

	[AutoBind("./Main/Base/BloodGroup/ActionPoint", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_actionPointRoot;

	[AutoBind("./Main/Base/BloodGroup/ActionPoint/HPValueProgress", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_actionPointBar;

	[AutoBind("./Main/Base/BloodGroup/ActionPoint/HpValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_actionPointText;

	public static BattleActorHuanShouDetailUIController CreateUIController(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastActorDetailUIPrefab.prefab"), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<BattleActorHuanShouDetailUIController>(gameObject);
	}

	public override void UpdateAndShowActorDetailUI(BattleActorInfo _1)
	{
		base.UpdateAndShowActorDetailUI(_1);
		if (_1 != null)
		{
			if (_1.BattleActor is BattleActorHuanShou battleActorHuanShou)
			{
				int num = battleActorHuanShou._0024Kj();
				int num2 = battleActorHuanShou._0024kj();
				m_actionPointBar.fillAmount = (float)num2 * 1f / (float)num;
				m_actionPointText.text = num2 + "/" + num;
				m_actionPointRoot.SetActiveSafely(_1: true);
			}
			else
			{
				m_actionPointRoot.SetActiveSafely(_1: false);
			}
		}
	}
}
