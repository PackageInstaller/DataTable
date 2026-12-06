using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterEffectModifier : MonoBehaviour
{
	public enum SourceType
	{
		Combater,
		Buff
	}

	public enum CombaterArgumentType
	{
		Attribute,
		Special
	}

	[Serializable]
	public class Source
	{
		public SourceType sourceType;

		public CombaterArgumentType cbtArgType;

		public CharacterAttribKey attrKey;

		public DCombatDefine.SpecialAttributeKey specKey;

		public string buffAlias;

		public DCombatDefine.BuffAttributeKey buffAttrKey;
	}

	public enum CalcType
	{
		Compare,
		Operator,
		Custom
	}

	public enum ModifyType
	{
		Active,
		Color,
		Float
	}

	[Serializable]
	public class Result
	{
		public CalcType calcType;

		public string calcParam;

		public ModifyType modifyType;

		public GameObject modifyGameObject;

		public string modifyParam;
	}

	public Source[] sources;

	public Result[] results;

	private DCombater _combater;

	private void Update()
	{
		Result[] array = results;
		foreach (Result result in array)
		{
			DoResult(result);
		}
	}

	public void SetCombater(DCombater combater)
	{
		_combater = combater;
	}

	private float GetSourceValue(int index = 0)
	{
		if (_combater == null)
		{
			return 0f;
		}
		if (index < 0 || index >= sources.Length)
		{
			return 0f;
		}
		if (sources.Length == 0)
		{
			return 0f;
		}
		Source source = sources[index];
		if (source.sourceType == SourceType.Combater)
		{
			if (source.cbtArgType == CombaterArgumentType.Attribute)
			{
				return _combater.GetAttributeValue(source.attrKey);
			}
			if (source.cbtArgType == CombaterArgumentType.Special)
			{
				return _combater.GetSpecialValue(source.specKey.ToString());
			}
		}
		else if (source.sourceType == SourceType.Buff && !source.buffAlias.IsNullOrEmpty())
		{
			DCombatBuff oneBuffOfAlias = _combater.GetOneBuffOfAlias(source.buffAlias);
			if (oneBuffOfAlias != null)
			{
				if (source.buffAttrKey == DCombatDefine.BuffAttributeKey.None)
				{
					return 1f;
				}
				return oneBuffOfAlias.GetValue(source.buffAttrKey);
			}
		}
		return 0f;
	}

	private void DoResult(Result result)
	{
		if (_combater == null || result == null || result.calcParam.IsNullOrEmpty() || result.modifyGameObject == null)
		{
			return;
		}
		float val = GetSourceValue();
		float num = 0f;
		if (result.calcType == CalcType.Compare)
		{
			string calcParam = result.calcParam;
			if (calcParam.Contains("&&"))
			{
				string[] array = calcParam.Split("&&");
				num = 1f;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (!Compare(array2[i]))
					{
						num = 0f;
						break;
					}
				}
			}
			else if (calcParam.Contains("||"))
			{
				string[] array3 = calcParam.Split("||");
				num = 0f;
				string[] array2 = array3;
				for (int i = 0; i < array2.Length; i++)
				{
					if (Compare(array2[i]))
					{
						num = 1f;
						break;
					}
				}
			}
			else
			{
				num = (Compare(calcParam) ? 1 : 0);
			}
		}
		else if (result.calcType == CalcType.Operator)
		{
			string[] array4 = result.calcParam.Split(';');
			if (array4.Length == 2)
			{
				num = Misc.FloatCalc(array4[0], val, array4[1].ToFloat());
			}
		}
		else
		{
			_ = result.calcType;
			_ = 2;
		}
		if (result.modifyType == ModifyType.Active)
		{
			result.modifyGameObject.SetActive(num > 0f);
		}
		else if (result.modifyType == ModifyType.Color && !result.modifyParam.IsNullOrEmpty())
		{
			Material material = result.modifyGameObject.GetComponent<Renderer>()?.material;
			if (material != null)
			{
				Color color = material.GetColor(result.modifyParam);
				color *= num;
				material.SetColor(result.modifyParam, color);
			}
		}
		else
		{
			if (result.modifyType != ModifyType.Float || result.modifyParam.IsNullOrEmpty())
			{
				return;
			}
			Material material2 = result.modifyGameObject.GetComponent<Renderer>()?.material;
			if (!(material2 != null))
			{
				return;
			}
			if (result.modifyParam.Contains(';'))
			{
				string[] array5 = result.modifyParam.Split(';');
				if (array5.Length == 2 && num > 0f)
				{
					material2.SetFloat(array5[0], array5[1].ToFloat());
				}
			}
			else
			{
				material2.SetFloat(result.modifyParam, num);
			}
		}
		bool Compare(string s)
		{
			string[] array6 = s.Split(';');
			if (array6.Length == 2)
			{
				return Misc.FloatCompare(array6[0], val, array6[1].ToFloat());
			}
			return false;
		}
	}
}
