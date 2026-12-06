using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EffectAnimSpeedCtrl : MonoBehaviour
{
	[Serializable]
	public struct StateSpeedPair
	{
		[Tooltip("Animator Controller 中 State 的名称（非 Clip 名）")]
		public string stateName;

		[Range(0f, 10f)]
		public float speed;
	}

	[CompilerGenerated]
	private sealed class CMIOGLHMFLI
	{
		public string stateName;

		internal bool MKEMMDPANNE(StateSpeedPair p)
		{
			return p.stateName == stateName;
		}

		public CMIOGLHMFLI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[SerializeField]
	[Range(0f, 10f)]
	[Tooltip("默认播放倍速（无状态覆盖时使用）")]
	private float _defaultSpeed = 1f;

	[SerializeField]
	[Tooltip("OnEnable 时自动应用速度，配合对象池使用")]
	private bool _applyOnEnable = true;

	[SerializeField]
	[Tooltip("按 Animator State 名称分别调速，为空则全部用 Default Speed")]
	private List<StateSpeedPair> _stateOverrides = new List<StateSpeedPair>();

	private Animator IOLNINABNNA;

	private int[] NPFEENPLECC;

	private float[] HKHHOJNCLJE;

	public void IEMELEECPBC()
	{
		if (IOLNINABNNA == null)
		{
			return;
		}
		if (_stateOverrides.Count > 0)
		{
			int shortNameHash = IOLNINABNNA.GetCurrentAnimatorStateInfo(0).shortNameHash;
			for (int i = 0; i < NPFEENPLECC.Length; i++)
			{
				if (NPFEENPLECC[i] == shortNameHash)
				{
					IOLNINABNNA.speed = HKHHOJNCLJE[i];
					return;
				}
			}
		}
		IOLNINABNNA.speed = _defaultSpeed;
	}

	private void Awake()
	{
		IOLNINABNNA = GetComponent<Animator>();
		KADDIEECPOJ();
	}

	public void BOCLKFPEKMF(string BJJOMCGHLOM, float GMLNMKJCLGK)
	{
		if (string.IsNullOrEmpty(BJJOMCGHLOM))
		{
			BOCLKFPEKMF(GMLNMKJCLGK);
			return;
		}
		for (int i = 0; i < _stateOverrides.Count; i++)
		{
			if (_stateOverrides.get_Item(i).stateName == BJJOMCGHLOM)
			{
				StateSpeedPair value = _stateOverrides.get_Item(i);
				value.speed = GMLNMKJCLGK;
				_stateOverrides.set_Item(i, value);
				HKHHOJNCLJE[i] = GMLNMKJCLGK;
				return;
			}
		}
		_stateOverrides.Add(new StateSpeedPair
		{
			stateName = BJJOMCGHLOM,
			speed = GMLNMKJCLGK
		});
		KADDIEECPOJ();
	}

	public void MLIBHMINKJF()
	{
		_defaultSpeed = 1f;
		_stateOverrides.Clear();
		KADDIEECPOJ();
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.speed = 1f;
		}
	}

	private void OnEnable()
	{
		if (_applyOnEnable)
		{
			IEMELEECPBC();
		}
	}

	public void LJCFKKIABPO(string BJJOMCGHLOM)
	{
		CMIOGLHMFLI CS_0024_003C_003E8__locals2 = new CMIOGLHMFLI();
		CS_0024_003C_003E8__locals2.stateName = BJJOMCGHLOM;
		int num = _stateOverrides.FindIndex((StateSpeedPair p) => p.stateName == CS_0024_003C_003E8__locals2.stateName);
		if (num >= 0)
		{
			_stateOverrides.RemoveAt(num);
			KADDIEECPOJ();
		}
	}

	public void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		_defaultSpeed = GMLNMKJCLGK;
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.speed = GMLNMKJCLGK;
		}
	}

	private void Update()
	{
		if (_stateOverrides.Count == 0 || IOLNINABNNA == null)
		{
			return;
		}
		int shortNameHash = IOLNINABNNA.GetCurrentAnimatorStateInfo(0).shortNameHash;
		for (int i = 0; i < NPFEENPLECC.Length; i++)
		{
			if (NPFEENPLECC[i] == shortNameHash)
			{
				IOLNINABNNA.speed = HKHHOJNCLJE[i];
				return;
			}
		}
		IOLNINABNNA.speed = _defaultSpeed;
	}

	private void KADDIEECPOJ()
	{
		int count = _stateOverrides.Count;
		NPFEENPLECC = new int[count];
		HKHHOJNCLJE = new float[count];
		for (int i = 0; i < count; i++)
		{
			NPFEENPLECC[i] = Animator.StringToHash(_stateOverrides.get_Item(i).stateName);
			HKHHOJNCLJE[i] = _stateOverrides.get_Item(i).speed;
		}
	}

	private void OnDisable()
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.speed = 1f;
		}
	}
}
