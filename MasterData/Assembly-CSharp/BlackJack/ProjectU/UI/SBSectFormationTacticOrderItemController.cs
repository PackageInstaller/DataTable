using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationTacticOrderItemController : UIControllerBase, IDropHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	public SBSectFormationTacticHeroItemController m_heroItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SerialNumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./FormGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tacticText;

	[AutoBind("./HeadDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroDummy;

	public SBSectFormationUITask.FormationActorTacticInfo TacticInfo { get; private set; }

	public int Index { get; private set; }

	public event Action<SBSectFormationTacticOrderItemController> EventOnDragBegin;

	public event Action<SBSectFormationTacticOrderItemController, Vector2> EventOnDrag;

	public event Action<SBSectFormationTacticOrderItemController> EventOnDragEnd;

	public event Action<SBSectFormationTacticOrderItemController> EventOnDrop;

	public event Action<SBSectFormationTacticOrderItemController> EventOnClickItem;

	public void CreateHeroItem(GameObject p1)
	{
		GameObject p2 = GameObjectUtility.CreateObject(p1, m_heroDummy);
		m_heroItemCtrl = GameObjectUtility.AddControllerToGameObject<SBSectFormationTacticHeroItemController>(p2);
		m_heroItemCtrl.SetSelect(p1: false);
	}

	public void SetButtonClickListener()
	{
		m_button.AddClickListener(OnClickOrderItem);
		m_heroItemCtrl.m_button.AddClickListener(OnClickOrderItem);
	}

	public void UpdateView(SBSectFormationUITask.FormationActorTacticInfo p1, int p2)
	{
		TacticInfo = p1;
		Index = p2;
		m_numText.text = UIUtility.GetComplexChineseNumber(p2 + 1);
		if (p1 != null)
		{
			m_heroItemCtrl.UpdateView(p1);
			ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = ConfigDataLoader.Instance.GetConfigDataSBSectActorAiTacticInfo(p1.TacticId);
			if (configDataSBSectActorAiTacticInfo != null)
			{
				m_tacticText.text = configDataSBSectActorAiTacticInfo.Name;
			}
		}
		m_stateCtrl.SetToUIStateExtra((p1 == null) ? "None" : "Normal", p2: false, p3: false);
	}

	public void SetStateOnDrag(bool p1)
	{
		m_heroItemCtrl.SetActiveSafely(!p1);
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (EventOnDragBegin != null)
		{
			EventOnDragBegin(this);
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (EventOnDrag != null)
		{
			EventOnDrag(this, p1.position);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (EventOnDragEnd != null)
		{
			EventOnDragEnd(this);
		}
	}

	public void OnDrop(PointerEventData p1)
	{
		if (EventOnDrop != null)
		{
			EventOnDrop(this);
		}
	}

	private void OnClickOrderItem()
	{
		if (EventOnClickItem != null)
		{
			EventOnClickItem(this);
		}
	}
}
