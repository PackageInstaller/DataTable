using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class PLHBBAGMJAG : MHBKGGJEDMD
{
	private AVG3DCommand_GlobalVariable EOBFGGHIAAG;

	public AVG3DCommandParameter OKGDADKEBFL;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (OKGDADKEBFL == null)
		{
			LoggerHelper.Info("AVG3DCommandGlobalVariable: Parameter is null.");
		}
		else if (OKGDADKEBFL.ParameterName == EFAILFEIEAK.lookAtType.ToString())
		{
			if (OKGDADKEBFL.ParameterType.IsEnum && OKGDADKEBFL.ParameterValue == null)
			{
				KABEFJGNOMD.IBLHFEPPAHI.KLGKEIEMABD = (KNBFPKMPLLC)(OKGDADKEBFL.ParameterValue ?? ((object)KNBFPKMPLLC.None));
			}
		}
		else if (OKGDADKEBFL.ParameterName == EFAILFEIEAK.lookAtSpeed.ToString())
		{
			KABEFJGNOMD.IBLHFEPPAHI.LookAtSpeed = (float)(OKGDADKEBFL.ParameterValue ?? ((object)0f));
		}
		else if (OKGDADKEBFL.ParameterName == EFAILFEIEAK.autoPlayPlot.ToString())
		{
			bool result;
			if (OKGDADKEBFL.ParameterValue is bool flag)
			{
				result = flag;
			}
			else if (OKGDADKEBFL.ParameterValue is string value)
			{
				bool.TryParse(value, out result);
			}
			else
			{
				LoggerHelper.Error($"AVG3DCommandGlobalVariable: Invalid autoPlayPlot value type. Expected bool or string. Parameter.ParameterValue={OKGDADKEBFL.ParameterValue}");
				result = false;
			}
			KABEFJGNOMD.AKFBPHIKGDJ.ILCJFAFDINH = result;
			KABEFJGNOMD.AKFBPHIKGDJ.CDMFIAJFILN = !result;
		}
		else if (OKGDADKEBFL.ParameterName == EFAILFEIEAK.charsPerSecond.ToString())
		{
			KABEFJGNOMD.AKFBPHIKGDJ.GAJAIDHHDLI = (float)(OKGDADKEBFL.ParameterValue ?? ((object)0.1f));
		}
		else if (OKGDADKEBFL.ParameterName == EFAILFEIEAK.lineIntervalDuration.ToString())
		{
			KABEFJGNOMD.AKFBPHIKGDJ.DMKDOEPOGCM = (float)(OKGDADKEBFL.ParameterValue ?? ((object)0.1f));
		}
		else if (OKGDADKEBFL.ParameterName == EFAILFEIEAK.voiceNotAffectedByPage.ToString() && OKGDADKEBFL.ParameterValue is bool iMBDBDFDNLH)
		{
			KABEFJGNOMD.IBLHFEPPAHI.OJHAKNGPOEN = iMBDBDFDNLH;
		}
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	public PLHBBAGMJAG(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			EOBFGGHIAAG = KILDIENPFIK as AVG3DCommand_GlobalVariable;
			OKGDADKEBFL = EOBFGGHIAAG.Parameter;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}
}
