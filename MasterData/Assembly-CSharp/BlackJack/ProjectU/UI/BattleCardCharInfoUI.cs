using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleCardCharInfoUI : BattleCardCharDetailInfoUIBase
{
	[AutoBind("./MainRoot/TopActorInfo/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodFormationActorInfoPrefab_01.prefab";

	public static BattleCardCharInfoUI Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardCharInfoUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodFormationActorInfoPrefab_01.prefab"), _1));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void RefreshUI(BattleCardInstanceInfo _1, bool _1)
	{
		base.RefreshUI(_1, _1);
		ActorSignCareerCtrl.SetInfo((m_previewActor == null) ? _1.CharCardConfig.CharacterId : m_previewActor._0024MIC(), m_propertyDummy);
	}
}
