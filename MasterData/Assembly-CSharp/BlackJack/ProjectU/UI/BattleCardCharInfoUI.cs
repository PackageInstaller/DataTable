using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleCardCharInfoUI : BattleCardCharDetailInfoUIBase
{
	[AutoBind("./MainRoot/TopActorInfo/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodFormationActorInfoPrefab_01.prefab";

	public static BattleCardCharInfoUI Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardCharInfoUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodFormationActorInfoPrefab_01.prefab"), p1));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void RefreshUI(BattleCardInstanceInfo p1, bool p2)
	{
		base.RefreshUI(p1, p2);
		ActorSignCareerCtrl.SetInfo((m_previewActor == null) ? p1.CharCardConfig.CharacterId : m_previewActor._0024IJC(), m_propertyDummy);
	}
}
