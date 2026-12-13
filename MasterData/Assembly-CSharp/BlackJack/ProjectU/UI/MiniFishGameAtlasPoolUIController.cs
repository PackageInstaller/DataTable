using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAtlasPoolUIController : MonoBehaviour
{
	private GameObjectPoolIns m_fishPool = new GameObjectPoolIns();

	public Image m_poolImage;

	public Text m_titleTxt;

	public Transform m_fishPrefab;

	private List<int> m_fishIds = new List<int>();

	public void Awake()
	{
		Init();
	}

	private void Init()
	{
		if (!(m_titleTxt != null))
		{
			Transform transform = base.transform.Find("TitleGroup1/TitleIconImage");
			m_poolImage = ((null != transform) ? transform.GetComponent<Image>() : null);
			m_titleTxt = base.transform.Find("TitleGroup1/Text").GetComponent<Text>();
			m_fishPrefab = base.transform.Find("Item1");
			m_fishPrefab.SetActiveSafely(_1: false);
			m_fishPool.Setup(m_fishPrefab.gameObject, base.transform.gameObject);
		}
	}

	public void UpdateView(int _1)
	{
		Init();
		bool _2 = false;
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(_1);
		int num = configDataFishLevelInfo?.FishList.Count ?? 0;
		m_fishIds.Clear();
		if (num > 0)
		{
			m_fishIds.AddRange(configDataFishLevelInfo.FishList);
		}
		m_fishIds.Sort(FishGameUtils.FishSortFunction);
		m_titleTxt.text = ConfigDataUtils._0024MGb(configDataFishLevelInfo.NameStrKey);
		if (null != m_poolImage)
		{
			m_poolImage.sprite = AssetUtility.GetSprite(configDataFishLevelInfo.ICON);
		}
		MiniFishGameAtlasPoolFishUIController miniFishGameAtlasPoolFishUIController = null;
		m_fishPool.Deactive();
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = m_fishPool.Allocate(out _2);
			miniFishGameAtlasPoolFishUIController = ((!_2) ? gameObject.GetComponent<MiniFishGameAtlasPoolFishUIController>() : gameObject.AddComponent<MiniFishGameAtlasPoolFishUIController>());
			miniFishGameAtlasPoolFishUIController.UpdateView(m_fishIds.get_Item(i));
		}
	}

	public void UpdateView(Dictionary<int, int> _1)
	{
		Init();
		bool _2 = false;
		MiniFishGameAtlasPoolFishUIController miniFishGameAtlasPoolFishUIController = null;
		m_fishPool.Deactive();
		m_fishIds.Clear();
		m_fishIds.AddRange(_1.Keys);
		m_fishIds.Sort(FishGameUtils.FishSortFunction);
		int num = 0;
		for (int i = 0; i < m_fishIds.Count; i++)
		{
			num += _1.get_Item(m_fishIds.get_Item(i));
			GameObject gameObject = m_fishPool.Allocate(out _2);
			miniFishGameAtlasPoolFishUIController = ((!_2) ? gameObject.GetComponent<MiniFishGameAtlasPoolFishUIController>() : gameObject.AddComponent<MiniFishGameAtlasPoolFishUIController>());
			miniFishGameAtlasPoolFishUIController.UpdateView(m_fishIds.get_Item(i), _1.get_Item(m_fishIds.get_Item(i)));
		}
		m_titleTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FishGameResultRecord1), num);
	}
}
