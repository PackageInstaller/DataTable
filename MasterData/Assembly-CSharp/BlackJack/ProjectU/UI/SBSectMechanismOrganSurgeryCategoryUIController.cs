using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryCategoryUIController : UIControllerBase
{
	private GameObjectPool<SBSectMechanismOrganSurgeryItemUIController> m_pool = new GameObjectPool<SBSectMechanismOrganSurgeryItemUIController>();

	private GameObjectPoolIns m_framePool = new GameObjectPoolIns();

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organSurgeryItemRoot;

	[AutoBind("./BookItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organSurgeryItemObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_layout;

	[AutoBind("./FrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frameRoot;

	[AutoBind("./FrameGroup/FrameItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frameObj;

	public event Action<int> EventOnOrganSurgeryItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_organSurgeryItemObj != null)
		{
			GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganSurgeryItemUIController>(m_organSurgeryItemObj);
		}
	}

	public void Init()
	{
		m_pool.Setup(m_organSurgeryItemObj, m_organSurgeryItemRoot);
		m_organSurgeryItemObj.SetActiveSafely(_1: false);
		m_framePool.Setup(m_frameObj, m_frameRoot);
		m_frameObj.SetActiveSafely(_1: false);
	}

	public void UpdateItem(int _1, List<int> _1)
	{
		m_pool.Deactive();
		foreach (int item in _1)
		{
			SBSectMechanismOrganSurgeryItemUIController sBSectMechanismOrganSurgeryItemUIController = m_pool.Allocate(out var _2);
			if (_2)
			{
				sBSectMechanismOrganSurgeryItemUIController.Init();
				sBSectMechanismOrganSurgeryItemUIController.EventOnClick += OnOrganSurgeryItemButtonClick;
			}
			sBSectMechanismOrganSurgeryItemUIController.UpdateItem(item);
		}
		ConfigDataSelfBuildSectOrganSurgeryCategoryInfo configDataSelfBuildSectOrganSurgeryCategoryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryCategoryInfo(_1);
		m_nameText.text = ConfigDataUtils._0024MGb(configDataSelfBuildSectOrganSurgeryCategoryInfo.NameStrKey);
		int num = _1.Count / m_layout.constraintCount;
		if (_1.Count % m_layout.constraintCount != 0)
		{
			num++;
		}
		m_framePool.Deactive();
		for (int i = 0; i < num; i++)
		{
			m_framePool.Allocate(out var _);
		}
	}

	private void OnOrganSurgeryItemButtonClick(int _1)
	{
		if (EventOnOrganSurgeryItemClick != null)
		{
			EventOnOrganSurgeryItemClick(_1);
		}
	}
}
