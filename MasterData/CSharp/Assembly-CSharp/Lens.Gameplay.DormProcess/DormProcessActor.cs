using Unity.Collections;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public abstract class DormProcessActor : MonoBehaviour
{
	[ReadOnly]
	public int id;

	public string remark;

	[HideInInspector]
	public Vector3 position;

	[HideInInspector]
	public Vector3 eulerAngles;

	[HideInInspector]
	public Vector3 scale = Vector3.one;

	private Transform m_tran;

	public GameObject m_entityGo;

	protected DormProcessLayout m_layout;

	protected bool m_IsDestroy;

	public virtual int ConfigId => -1;

	public GameObject GetEntityGo => m_entityGo;

	public Transform Tran
	{
		get
		{
			if (m_tran == null)
			{
				Init();
			}
			return m_tran;
		}
	}

	public bool IsLoadCompleted { get; protected set; }

	public virtual void Init()
	{
		m_tran = transform;
		m_tran.localPosition = position;
		m_tran.localEulerAngles = eulerAngles;
		m_tran.localScale = scale;
	}

	public void InitLayout(DormProcessLayout layout)
	{
		m_layout = layout;
	}

	public virtual void UpdateSetting()
	{
	}

	private void OnDestroy()
	{
		if (!m_IsDestroy)
		{
			Destroy();
		}
	}

	public virtual void Destroy()
	{
		m_IsDestroy = true;
	}

	public virtual void OnBeforeSave()
	{
	}

	public virtual void OnAfterSave()
	{
	}

	public virtual void Editor_Init()
	{
	}

	public virtual void Runtime_Init()
	{
	}

	public void Update()
	{
		OnUpdate(Time.deltaTime);
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnFragmentStart()
	{
		m_tran.localPosition = position;
		m_tran.localEulerAngles = eulerAngles;
		m_tran.localScale = scale;
	}

	public virtual void OnFragmentStop()
	{
	}

	public virtual void OnSectionEnd()
	{
	}
}
