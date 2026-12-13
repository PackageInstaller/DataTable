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

	public void Show(long _1, int _1, CharacterDetailDataType _1)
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
			SoulItemInfo soulItemInfo = obj.GamePlayer._0024JhD<SoulItemInfo>(_1);
			mItemCtrl.SetItemInfo(soulItemInfo, _1: false, _1);
			IStaticActor staticActor = obj.GamePlayer._0024qmD(_1);
			m_imgChr.sprite = AssetUtility.GetAsset<Sprite>(staticActor._0024Old().GetCharacterHeadIconPath(staticActor._0024NIC()));
		}
	}
}
