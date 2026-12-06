using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Auto)]
public struct AEMBFNBBPAN
{
	private readonly bool AAFMDLHMOGA;

	private readonly int CHFMAGEFNLK;

	private readonly string GJAKKADMMNN;

	private readonly int JMFOIENFPFJ;

	private readonly object CJCNPNHPIMH;

	private readonly MGMJLPEHNMC GKDNDEJBHCE;

	private readonly string LPBNLNGJLHJ;

	public bool AFFJPPPMDLD => AAFMDLHMOGA;

	public int ADKKCCMNPCJ
	{
		get
		{
			if (!AAFMDLHMOGA)
			{
				throw new Exception("Data is invalid.");
			}
			return CHFMAGEFNLK;
		}
	}

	public string OBMPCABEPHF
	{
		get
		{
			if (!AAFMDLHMOGA)
			{
				throw new Exception("Data is invalid.");
			}
			return GJAKKADMMNN;
		}
	}

	public int GMMDDKGEFAI
	{
		get
		{
			if (!AAFMDLHMOGA)
			{
				throw new Exception("Data is invalid.");
			}
			return JMFOIENFPFJ;
		}
	}

	public object CEGOMBCLFEM
	{
		get
		{
			if (!AAFMDLHMOGA)
			{
				throw new Exception("Data is invalid.");
			}
			return CJCNPNHPIMH;
		}
	}

	public MGMJLPEHNMC OFCHBADIANN
	{
		get
		{
			if (!AAFMDLHMOGA)
			{
				throw new Exception("Data is invalid.");
			}
			return GKDNDEJBHCE;
		}
	}

	public string CBKAMNBKFLA
	{
		get
		{
			if (!AAFMDLHMOGA)
			{
				throw new Exception("Data is invalid.");
			}
			return LPBNLNGJLHJ;
		}
	}

	public AEMBFNBBPAN(int NGKNEEBMAAD, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB, MGMJLPEHNMC PKLHLHFFCLD, string JNKJGPLPKNN)
	{
		AAFMDLHMOGA = true;
		CHFMAGEFNLK = NGKNEEBMAAD;
		GJAKKADMMNN = LCHEENAAGGA;
		JMFOIENFPFJ = OFEAMDIDEMG;
		CJCNPNHPIMH = LCHDHKPOFMB;
		GKDNDEJBHCE = PKLHLHFFCLD;
		LPBNLNGJLHJ = JNKJGPLPKNN;
	}
}
