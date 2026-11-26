using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboArenaSystem;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetDuelRecElement : UIModule
{
	protected const string IMG_REC_ELEMENT_ICON1 = "img_recElementIcon1";

	protected const string COLOR_REC_ELEMENT_ICON1 = "color_recElementIcon1";

	protected const string IMG_REC_ELEMENT_ICON2 = "img_recElementIcon2";

	protected const string COLOR_REC_ELEMENT_ICON2 = "color_recElementIcon2";

	protected LImageBinderWrap<string> m_imgRecElementIcon1;

	protected LImageBinderWrapColor m_colorRecElementIcon1;

	protected LImageBinderWrap<string> m_imgRecElementIcon2;

	protected LImageBinderWrapColor m_colorRecElementIcon2;

	private const string TXT_REC_LEVEL = "txt_recLevel";

	private const int ElementLight = 8;

	private const int ElementDark = 9;

	private static readonly Dictionary<int, string> s_petElementColor = new Dictionary<int, string>
	{
		{ 1, "#E14F47" },
		{ 2, "#FF9537" },
		{ 3, "#CE8556" },
		{ 4, "#9BCE50" },
		{ 5, "#59D7D4" },
		{ 6, "#60BBFF" },
		{ 7, "#708BFF" },
		{ 8, "#FFF157" },
		{ 9, "#8C7195" }
	};

	private LTextMeshProUGUIBinderWrap<string> m_txtRecLevel;

	private bool m_hasTxtRecLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRecElementIcon1 = new LImageBinderWrap<string>("img_recElementIcon1", bind);
		m_colorRecElementIcon1 = new LImageBinderWrapColor("color_recElementIcon1", bind);
		m_imgRecElementIcon2 = new LImageBinderWrap<string>("img_recElementIcon2", bind);
		m_colorRecElementIcon2 = new LImageBinderWrapColor("color_recElementIcon2", bind);
	}

	public override void Created()
	{
		m_hasTxtRecLevel = bind != null && bind.HasBinder("txt_recLevel");
		if (m_hasTxtRecLevel)
		{
			m_txtRecLevel = new LTextMeshProUGUIBinderWrap<string>("txt_recLevel", bind);
		}
	}

	public void InitModule(int levelId)
	{
		CalcRecElements(levelId);
	}

	public void InitBoss(int bossId)
	{
		if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().HasKey(bossId))
		{
			Dictionary<int, int> elementScores = new Dictionary<int, int>();
			AccumulateElementScores(elementScores, TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(bossId).element);
			ApplyRecElements(elementScores);
		}
	}

	public void SetRecLevel(int levelId)
	{
		if (m_hasTxtRecLevel && TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(levelId))
		{
			m_txtRecLevel.Value = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId).recommendLevel.ToString();
		}
	}

	private void CalcRecElements(int levelId)
	{
		if (!TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(levelId))
		{
			return;
		}
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		Dictionary<int, int> elementScores = new Dictionary<int, int>();
		if (data.enemy != null)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int item in data.enemy)
			{
				if (hashSet.Add(item))
				{
					if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(item))
					{
						return;
					}
					AccumulateElementScores(elementScores, TDBaseTable<TDPetTable, TDPet, int>.GetData(item).element);
				}
			}
		}
		ApplyRecElements(elementScores);
	}

	private static void AccumulateElementScores(Dictionary<int, int> elementScores, List<int> elementIds)
	{
		if (elementIds == null)
		{
			return;
		}
		foreach (int elementId in elementIds)
		{
			if (!TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().HasKey(elementId))
			{
				continue;
			}
			List<List<int>> restraint = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(elementId).restraint;
			if (restraint == null)
			{
				continue;
			}
			foreach (List<int> item in restraint)
			{
				if (item != null && item.Count >= 2)
				{
					int key = item.get_Item(0);
					elementScores.TryGetValue(key, out var value);
					if (elementId == 8 || elementId == 9)
					{
						elementScores.set_Item(key, value - item.get_Item(1));
					}
					else
					{
						elementScores.set_Item(key, value + item.get_Item(1));
					}
				}
			}
		}
	}

	private void ApplyRecElements(Dictionary<int, int> elementScores)
	{
		var (elementId, elementId2) = KiboArenaSystemManager.SelectRecommendElements(elementScores);
		SetRecElementView(elementId, isFirst: true);
		SetRecElementView(elementId2, isFirst: false);
	}

	private void SetRecElementView(int elementId, bool isFirst)
	{
		if (!TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().HasKey(elementId))
		{
			return;
		}
		string[] petPuzzleIcon = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(elementId).petPuzzleIcon;
		string value = ((petPuzzleIcon != null && petPuzzleIcon.Length > 1) ? petPuzzleIcon[1] : string.Empty);
		Color color = default;
		bool flag = s_petElementColor.TryGetValue(elementId, out var value2);
		if (flag)
		{
			ColorUtility.TryParseHtmlString(value2, out color);
		}
		if (isFirst)
		{
			m_imgRecElementIcon1.Value = value;
			if (flag)
			{
				m_colorRecElementIcon1.Value = color;
			}
		}
		else
		{
			m_imgRecElementIcon2.Value = value;
			if (flag)
			{
				m_colorRecElementIcon2.Value = color;
			}
		}
	}
}
