using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulPackSetConfirmItem : UIControllerBase
{
	private CommonItemIconUIController mItemCtrl;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemRoot;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgChr;

	public void Show(long p1, int p2, CharacterDetailDataType p3)
	{
		if (mItemCtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_goItemRoot.transform, worldPositionStays: false);
			mItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			mItemCtrl.Init();
			mItemCtrl.RegisterDefaultItemClick();
		}
		if (mItemCtrl != null)
		{
			ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			SoulItemInfo p4 = obj.GamePlayer._0024LiD<SoulItemInfo>(p1);
			mItemCtrl.SetItemInfo(p4, p2: false, p3);
			IStaticActor staticActor = obj.GamePlayer._0024snD(p2);
			m_imgChr.sprite = AssetUtility.GetAsset<Sprite>(staticActor._0024Qmd().GetCharacterHeadIconPath(staticActor._0024JJC()));
		}
	}
}
