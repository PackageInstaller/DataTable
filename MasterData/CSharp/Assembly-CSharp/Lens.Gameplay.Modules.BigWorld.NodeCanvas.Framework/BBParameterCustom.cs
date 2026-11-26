using System;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

[Serializable]
public class BBParameterCustom : BBParameter
{
	private Variable m_Var;

	public override Type varType
	{
		get
		{
			if (m_Var == null)
			{
				return null;
			}
			return m_Var.varType;
		}
	}

	protected override void SetDefaultValue()
	{
	}

	protected override void Bind(Variable data)
	{
		m_Var = data;
	}

	public override object GetValueBoxed()
	{
		return m_Var.value;
	}

	public override void SetValueBoxed(object value)
	{
		m_Var.value = value;
	}
}
