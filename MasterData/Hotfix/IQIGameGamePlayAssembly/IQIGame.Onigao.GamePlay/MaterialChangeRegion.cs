using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class MaterialChangeRegion : MonoBehaviour, IBetterPrioritizElement
{
	public enum MatChangeTimeType
	{
		None,
		Night,
		Day
	}

	public enum MatChangeValueType
	{
		Float = 1
	}

	[Serializable]
	public class MatChangeValue
	{
		public MatChangeTimeType timeType = MatChangeTimeType.Night;

		public string name;

		public MatChangeValueType valueType = MatChangeValueType.Float;

		public float floatValue;
	}

	public LayerMask checkLayerMask = 384;

	[SerializeField]
	private int _priority;

	public bool ignoreChangedTime;

	public MatChangeValue[] matChangeValues;

	private HashSet<IMaterialChangeable> materialChangeables = new HashSet<IMaterialChangeable>();

	private Action<IMaterialChangeable> onMatChangeableDestroy;

	public int priority
	{
		get
		{
			return _priority;
		}
		set
		{
			_priority = value;
		}
	}

	public static MatChangeTimeType globalTime { get; private set; } = MatChangeTimeType.Night;

	private static event Action changeTimeEvent;

	public static void InvokeChangeTime(MatChangeTimeType timeType)
	{
		if (globalTime != timeType)
		{
			globalTime = timeType;
			changeTimeEvent?.Invoke();
		}
	}

	private void Awake()
	{
		if (!ignoreChangedTime)
		{
			changeTimeEvent += OnChangeGlobalTime;
		}
		onMatChangeableDestroy = MatChangeableDestroy;
	}

	private void OnDestroy()
	{
		changeTimeEvent -= OnChangeGlobalTime;
	}

	private void OnChangeGlobalTime()
	{
		foreach (IMaterialChangeable materialChangeable in materialChangeables)
		{
			materialChangeable?.RefreshMatRegion(this);
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (!(other == null) && ((1 << other.gameObject.layer) & (int)checkLayerMask) != 0)
		{
			IMaterialChangeable component = other.GetComponent<IMaterialChangeable>();
			if (component != null && component.AddMatChangeRegion(this))
			{
				materialChangeables.Add(component);
				component.RegisterDestroyEvent(onMatChangeableDestroy);
			}
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (!(other == null) && ((1 << other.gameObject.layer) & (int)checkLayerMask) != 0)
		{
			IMaterialChangeable component = other.GetComponent<IMaterialChangeable>();
			if (component != null && component.RemoveMatChangeRegion(this))
			{
				materialChangeables.Remove(component);
				component.UnRegisterDestroyEvent(onMatChangeableDestroy);
			}
		}
	}

	private void MatChangeableDestroy(IMaterialChangeable changeable)
	{
		materialChangeables.Remove(changeable);
	}

	public bool ChangeMaterialValue(IMaterialChangeable materialChangeable)
	{
		if (materialChangeable == null)
		{
			return false;
		}
		if (matChangeValues.Length == 0)
		{
			return false;
		}
		if (ignoreChangedTime)
		{
			ChangeMatValueInternal(materialChangeable, matChangeValues[0]);
			return true;
		}
		for (int i = 0; i < matChangeValues.Length; i++)
		{
			MatChangeValue matChangeValue = matChangeValues[i];
			if (matChangeValue.timeType == globalTime)
			{
				ChangeMatValueInternal(materialChangeable, matChangeValue);
				return true;
			}
		}
		return false;
	}

	private void ChangeMatValueInternal(IMaterialChangeable materialChangeable, MatChangeValue mv)
	{
		if (mv.valueType == MatChangeValueType.Float)
		{
			materialChangeable.MatSetFloat(mv.name, mv.floatValue);
		}
	}
}
