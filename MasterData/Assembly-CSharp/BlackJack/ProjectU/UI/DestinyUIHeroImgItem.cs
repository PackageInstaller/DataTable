using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class DestinyUIHeroImgItem : UIControllerBase
{
	private GameObject m_prefabpainting;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
		ClearPrefab();
	}

	private void ClearPrefab()
	{
		if (m_prefabpainting != null)
		{
			Object.Destroy(m_prefabpainting);
		}
		m_prefabpainting = null;
	}

	public void ShowChr(int _1)
	{
		if (m_prefabpainting != null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterShowInfo().HeroPainting);
			if (asset != null)
			{
				m_prefabpainting = GameObjectInstanteUtil.Instantiate(asset);
				m_prefabpainting.transform.SetParent(gameObject.transform, worldPositionStays: false);
			}
		}
	}

	public void SetDark(bool _1)
	{
		if (!(m_prefabpainting == null))
		{
			CommonUIStateController component = m_prefabpainting.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra(_1 ? "Dark" : "Normal");
			}
		}
	}
}
