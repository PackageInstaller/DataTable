using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardHeroNameUICntroller : UIControllerBase
{
	private GameObject m_namePrefabObj;

	[AutoBind("./HeroNameDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_heroNameDummy;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_text;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_textNum;

	public void UpdateView(CharSimplestInfo p1)
	{
		gameObject.SetActiveSafely(p1 != null);
		if (p1 == null)
		{
			return;
		}
		m_textNum.text = p1.BattlePower.ToString();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		if (configDataCharacterInfo != null && !string.IsNullOrEmpty(configDataCharacterInfo.GetCharacterNameImgPath()))
		{
			if (m_namePrefabObj != null)
			{
				Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_heroNameDummy.transform, worldPositionStays: false);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
