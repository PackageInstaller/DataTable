using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleEggIncubate : UIModule
{
	private const string BTN_CLOSE = "btn_close";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private const string CELL_BALL_Trans_1 = "cell_BallTrans1";

	private const string CELL_BALL_Trans_2 = "cell_BallTrans2";

	private const string CELL_BALL_Trans_3 = "cell_BallTrans3";

	private RectTransform m_cellBallTrans1;

	private RectTransform m_cellBallTrans2;

	private RectTransform m_cellBallTrans3;

	private PageEggIncubate m_parentPage;

	private CellAttrBall m_cellAttrBall1;

	private CellAttrBall m_cellAttrBall2;

	private CellAttrBall m_cellAttrBall3;

	private List<CellAttrBall> m_attrBalls = new List<CellAttrBall>();

	private PetStore petStore;

	private int m_stageNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_cellBallTrans1 = bind.GetComponent<RectTransform>("cell_BallTrans1");
		m_cellBallTrans2 = bind.GetComponent<RectTransform>("cell_BallTrans2");
		m_cellBallTrans3 = bind.GetComponent<RectTransform>("cell_BallTrans3");
	}

	public override void Created()
	{
		m_parentPage = parent as PageEggIncubate;
		m_btnClose.Add = OnBgButtonClicked;
		if (m_cellBallTrans1 != null)
		{
			m_cellAttrBall1 = AddModuleMulti<CellAttrBall, GameObject>(this, m_cellBallTrans1.gameObject);
			m_attrBalls.Add(m_cellAttrBall1);
		}
		if (m_cellBallTrans2 != null)
		{
			m_cellAttrBall2 = AddModuleMulti<CellAttrBall, GameObject>(this, m_cellBallTrans2.gameObject);
			m_attrBalls.Add(m_cellAttrBall2);
		}
		if (m_cellBallTrans3 != null)
		{
			m_cellAttrBall3 = AddModuleMulti<CellAttrBall, GameObject>(this, m_cellBallTrans3.gameObject);
			m_attrBalls.Add(m_cellAttrBall3);
		}
		for (int i = 1; i <= m_attrBalls.Count; i++)
		{
			CellAttrBallParams data = new CellAttrBallParams
			{
				index = i,
				imgBall = "",
				imgIcon = "",
				attrName = "",
				attrInfo = "",
				isSelected = false,
				onClickCallback = null
			};
			m_attrBalls.get_Item(i - 1).SetData(data);
			m_attrBalls.get_Item(i - 1).gameObject.SetActive(value: false);
		}
	}

	public void initEggIncubate(ulong guid = 0uL)
	{
		m_stageNum = 0;
		petStore = StoreManager.GetStore<PetStore>();
		if (guid != 0L)
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petStore.GetPet(guid).configId);
			List<int> element = data.element;
			List<int> race = data.race;
			for (int i = 0; i < element.Count; i++)
			{
				m_cellAttrBall1.SetAddName(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(i)).abbrName.value);
			}
			for (int j = 0; j < race.Count; j++)
			{
				m_cellAttrBall2.SetAddName(TDBaseTable<TDPetRaceTable, TDPetRace, int>.GetData(race.get_Item(j)).raceType.value);
			}
			m_cellAttrBall3.SetAddName("S");
		}
	}

	private void OnBgButtonClicked()
	{
		if (m_stageNum < m_attrBalls.Count)
		{
			m_attrBalls.get_Item(m_stageNum).gameObject.SetActive(value: true);
			m_stageNum++;
		}
		else
		{
			m_parentPage?.Go2Stage(EIncubateStage.GetPet);
		}
	}
}
