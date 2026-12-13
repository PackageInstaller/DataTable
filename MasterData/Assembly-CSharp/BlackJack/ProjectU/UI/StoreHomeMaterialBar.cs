using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreHomeMaterialBar : UIControllerBase
{
	private UTuple<Image, Text, GameObject>[] m_materialInfos;

	private int[] m_showHomeMaterialIds;

	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeItem1;

	[AutoBind("./Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeItem2;

	[AutoBind("./Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeItem3;

	[AutoBind("./Item4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeItem4;

	[AutoBind("./Item5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeItem5;

	[AutoBind("./Item1/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_homeItem1Icon;

	[AutoBind("./Item1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_homeItem1Count;

	[AutoBind("./Item2/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_homeItem2Icon;

	[AutoBind("./Item2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_homeItem2Count;

	[AutoBind("./Item3/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_homeItem3Icon;

	[AutoBind("./Item3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_homeItem3Count;

	[AutoBind("./Item4/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_homeItem4Icon;

	[AutoBind("./Item4/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_homeItem4Count;

	[AutoBind("./Item5/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_homeItem5Icon;

	[AutoBind("./Item5/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_homeItem5Count;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_materialInfos = new UTuple<Image, Text, GameObject>[5]
		{
			new UTuple<Image, Text, GameObject>(m_homeItem1Icon, m_homeItem1Count, m_homeItem1),
			new UTuple<Image, Text, GameObject>(m_homeItem2Icon, m_homeItem2Count, m_homeItem2),
			new UTuple<Image, Text, GameObject>(m_homeItem3Icon, m_homeItem3Count, m_homeItem3),
			new UTuple<Image, Text, GameObject>(m_homeItem4Icon, m_homeItem4Count, m_homeItem4),
			new UTuple<Image, Text, GameObject>(m_homeItem5Icon, m_homeItem5Count, m_homeItem5)
		};
		m_showHomeMaterialIds = new int[5] { 402081002, 402081003, 402081004, 402081005, 402081006 };
	}

	public void ShowHomeMaterial()
	{
		for (int i = 0; i < m_materialInfos.Length; i++)
		{
			if (i >= m_showHomeMaterialIds.Length)
			{
				m_materialInfos[i].Item3.gameObject.SetActiveSafely(_1: false);
				continue;
			}
			m_materialInfos[i].Item3.gameObject.SetActiveSafely(_1: true);
			int num = PlayerContext.GamePlayer._0024Qtd(m_showHomeMaterialIds[i], ItemType.ItemType_HomeMaterial);
			m_materialInfos[i].Item2.SetTextSafely(num);
			ConfigDataItemInfo configDataItemInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataItemInfo(m_showHomeMaterialIds[i]);
			if (configDataItemInfo != null)
			{
				Sprite sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
				m_materialInfos[i].Item1.SetSpriteSafely(sprite);
			}
		}
	}
}
