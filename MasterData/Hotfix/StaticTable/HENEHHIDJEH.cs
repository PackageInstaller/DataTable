public struct HENEHHIDJEH
{
	private readonly string[] MDDEKHOLIJJ;

	private int DNMPBBMOBNG;

	public int FCIIPMMABOG(int ILCDJPJKMIA = 0)
	{
		if (!int.TryParse(MDDEKHOLIJJ.HEJGPLMDMNJ(DNMPBBMOBNG++), out var result))
		{
			int num = DNMPBBMOBNG - 1;
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("[ArgsReader] ReadInt解析错误！Index:{0} 使用容错默认值:{1}  Args:{2}", num, ILCDJPJKMIA, string.Join(",", MDDEKHOLIJJ)));
			return ILCDJPJKMIA;
		}
		return result;
	}

	public PFOKKIECJCM LBHCLGNABIC(PFOKKIECJCM ILCDJPJKMIA = default(PFOKKIECJCM))
	{
		string text = MDDEKHOLIJJ.HEJGPLMDMNJ(DNMPBBMOBNG++);
		if (text == null)
		{
			int num = DNMPBBMOBNG - 1;
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("[ArgsReader] ReadExpressionParam解析错误！Index:{0}  使用容错默认值：{1} Args: {2}", num, ILCDJPJKMIA, string.Join(",", MDDEKHOLIJJ)));
			return ILCDJPJKMIA;
		}
		return new PFOKKIECJCM(text);
	}

	public bool GNJBIHAMMGI(bool ILCDJPJKMIA = false)
	{
		string text = MDDEKHOLIJJ.HEJGPLMDMNJ(DNMPBBMOBNG++);
		if (!(text == "1"))
		{
			if (text == "0")
			{
				return false;
			}
			int num = DNMPBBMOBNG - 1;
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("[ArgsReader] ReadBool解析错误！Index:{0}  使用容错默认值:{1}  Args:{2}", num, ILCDJPJKMIA, string.Join(",", MDDEKHOLIJJ)));
			return ILCDJPJKMIA;
		}
		return true;
	}

	public T NEHFJJFPKGD<T>() where T : struct
	{
		string text = MDDEKHOLIJJ.HEJGPLMDMNJ(DNMPBBMOBNG++);
		if (string.IsNullOrWhiteSpace(text))
		{
			int num = DNMPBBMOBNG - 1;
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("[ArgsReader] ReadEnum解析错误！Index:{0}  Args:{1}", num, string.Join(",", MDDEKHOLIJJ)));
			return default;
		}
		return text.CDDOOMEOCPC<T>();
	}

	public uint EIEFLGHACIC(uint ILCDJPJKMIA = 0u)
	{
		if (!uint.TryParse(MDDEKHOLIJJ.HEJGPLMDMNJ(DNMPBBMOBNG++), out var result))
		{
			int num = DNMPBBMOBNG - 1;
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("[ArgsReader] ReadUint解析错误！Index:{0}  使用容错默认值:{1}  Args:{2}", num, ILCDJPJKMIA, string.Join(",", MDDEKHOLIJJ)));
			return ILCDJPJKMIA;
		}
		return result;
	}

	public HENEHHIDJEH(string[] FJOHFBDLKDH, int INLLLLLKLDA = 0)
	{
		MDDEKHOLIJJ = FJOHFBDLKDH;
		DNMPBBMOBNG = INLLLLLKLDA;
	}

	public ulong MAIDNEBNAPL(ulong ILCDJPJKMIA = 0uL)
	{
		if (!ulong.TryParse(MDDEKHOLIJJ.HEJGPLMDMNJ(DNMPBBMOBNG++), out var result))
		{
			int num = DNMPBBMOBNG - 1;
			NKPCJIMOOLG.HCACLDKOOCC(string.Format("[ArgsReader] ReadUlong解析错误！Index:{0}  使用容错默认值:{1}  Args:{2}", num, ILCDJPJKMIA, string.Join(",", MDDEKHOLIJJ)));
			return ILCDJPJKMIA;
		}
		return result;
	}
}
