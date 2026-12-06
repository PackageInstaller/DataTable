using System.Reflection;

[DefaultMember("Item")]
public struct JGOIIBJJOOB
{
	public const int OIONPMGFGGK = 3;

	public const int KCKLADJCJDK = -1;

	public int MOEPAANILKE;

	public int LKEFNJGIDOM;

	public int EICGBFLCCOK;

	public static readonly JGOIIBJJOOB FMGDOJANIPK = new JGOIIBJJOOB
	{
		MOEPAANILKE = -1,
		LKEFNJGIDOM = -1,
		EICGBFLCCOK = -1
	};

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => MOEPAANILKE, 
			1 => LKEFNJGIDOM, 
			2 => EICGBFLCCOK, 
			_ => -1, 
		};
	}

	public void HPBNKJPDKIC(int JFDBEBMJNEE, int IMBDBDFDNLH)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			MOEPAANILKE = value;
			break;
		case 1:
			LKEFNJGIDOM = value;
			break;
		case 2:
			EICGBFLCCOK = value;
			break;
		}
	}

	public void GGMBBFPLMHH()
	{
		MOEPAANILKE = -1;
		LKEFNJGIDOM = -1;
		EICGBFLCCOK = -1;
	}
}
