using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaOperandAttr : TFormulaOperand<LFloat>
{
	private enum EOperatorType
	{
		None,
		Attribute,
		Lv,
		Guid
	}

	private EAttributeType m_attrType;

	private AttributeProperty m_Attr;

	private EOperatorType m_OperatorType;

	public override EFormulaOperandType opType => EFormulaOperandType.Attr;

	public override LFloat GetValue(IFormulaObject rSelf, IFormulaObject rTarget)
	{
		if (m_Attr == null)
		{
			return LFloat.zero;
		}
		return m_OperatorType switch
		{
			EOperatorType.Attribute => m_Attr.Get(m_attrType), 
			EOperatorType.Lv => new LFloat(m_Attr.lv), 
			EOperatorType.Guid => new LFloat(m_Attr.guid), 
			_ => LFloat.zero, 
		};
	}

	protected override void Set(object param)
	{
		if (param == null)
		{
			return;
		}
		if (!(param is AttributeProperty attr))
		{
			if (param is string text)
			{
				if (text == "lv")
				{
					m_OperatorType = EOperatorType.Lv;
					return;
				}
				if (text == "guid")
				{
					m_OperatorType = EOperatorType.Guid;
					return;
				}
				if (Enum.TryParse<EAttributeType>(text, ignoreCase: true, out m_attrType))
				{
					m_OperatorType = EOperatorType.Attribute;
					return;
				}
				LogGame.LogError("公式获取属性指定类型时失败，属性类型[" + text + "]");
				m_OperatorType = EOperatorType.None;
			}
		}
		else
		{
			m_Attr = attr;
		}
	}

	public override string ToString()
	{
		if (m_OperatorType == EOperatorType.Attribute)
		{
			return $"{m_attrType}:{m_Attr?.Get(m_attrType) ?? ((LFloat)0)}";
		}
		return $"{m_OperatorType}: {GetValue(null, null).ToString()}";
	}

	public override void Reset()
	{
		base.Reset();
		m_attrType = EAttributeType.Min;
		m_Attr = null;
	}

	public void ClearProperty()
	{
		m_Attr = null;
	}
}
