using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EnergyDescUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EnergyDescUILayer",
			m_layerResPath = ConstDefine.m_energyDescResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EnergyDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EnergyDescUIController"),
			m_ctrlName = "EnergyDescUIController"
		}
	};

	public static readonly string m_worldCornerKey = "worldcorner";

	private EnergyDescUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EnergyDescUITask StartTask(Vector3[] p1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EnergyDescUITask).Name);
		uIIntentCustom.SetParam(m_worldCornerKey, p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is EnergyDescUITask result))
		{
			Debug.LogError("start EnergyDescUITask error! ");
			return null;
		}
		return result;
	}

	public EnergyDescUITask(string p1)
		: base(p1)
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as EnergyDescUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += OnCloseCb;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		_ = m_mainCtrl != null;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			Vector3[] array = ((m_currIntent is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<Vector3[]>(m_worldCornerKey) : null);
			if (array != null)
			{
				Vector3 rhs = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
				Vector3 rhs2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
				RectTransform component = MainLayer.LayerPrefabRoot.transform.GetChild(0).gameObject.GetComponent<RectTransform>();
				Matrix4x4 worldToLocalMatrix = MainLayer.LayerPrefabRoot.transform.GetComponent<RectTransform>().worldToLocalMatrix;
				for (int i = 0; i < 4; i++)
				{
					Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(array[i]);
					rhs = Vector3.Min(lhs, rhs);
					rhs2 = Vector3.Max(lhs, rhs2);
				}
				float num = (rhs.x + rhs2.x) / 2f;
				float num2 = rhs.y - 10f;
				Vector2 vector = new Vector2(num, num2) - new Vector2(component.pivot.x * component.rect.size.x, component.pivot.y * component.rect.size.y);
				Vector2 vector2 = new Vector2(num, num2) + new Vector2((1f - component.pivot.x) * component.rect.size.x, (1f - component.pivot.y) * component.rect.size.y);
				RectTransform component2 = MainLayer.LayerPrefabRoot.transform.GetComponent<RectTransform>();
				Bounds bounds = new Bounds(component2.rect.center, component2.rect.size);
				Bounds bounds2 = new Bounds(vector, Vector3.zero);
				bounds2.Encapsulate(vector2);
				float num3 = 0f;
				float num4 = 0f;
				if (bounds2.min.x < bounds.min.x)
				{
					num3 = bounds.min.x - bounds2.min.x;
				}
				else if (bounds2.max.x > bounds.max.x)
				{
					num3 = bounds.max.x - bounds2.max.x;
				}
				if (bounds2.min.y < bounds.min.y)
				{
					num4 = bounds.min.y - bounds2.min.y;
				}
				else if (bounds2.max.y > bounds.max.y)
				{
					num4 = bounds.max.y - bounds2.max.y;
				}
				component.anchoredPosition = new Vector2(num + num3, num2 + num4);
			}
		}
		m_mainCtrl.UpdateView();
	}

	private void OnCloseCb()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}
}
