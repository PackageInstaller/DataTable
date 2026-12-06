using System;
using System.Collections.Generic;
using System.IO;
using Google.Protobuf;

internal class LAKDCOPGGBL<TW, T> : global::JHOJNJJCJDJ<T> where TW : global::LINLNMOMNGG<T>, IMessage<TW>, new() where T : FNJFJGIKAEC, IMessage<T>
{
	private struct AFJJOBGEIMA
	{
		public uint CBMMNJHIOLH;

		public Dictionary<uint, (uint, uint)> JGHOMMNALCB;

		public AFJJOBGEIMA(BPFEHBLMNJH EGEJNCMLFMN)
		{
			CBMMNJHIOLH = EGEJNCMLFMN.CBMMNJHIOLH;
			JGHOMMNALCB = new Dictionary<uint, (uint, uint)>();
			foreach (KeyValuePair<uint, DOMBIOPCGLK> item in EGEJNCMLFMN.JGHOMMNALCB)
			{
				JGHOMMNALCB.Add(item.Key, (item.Value.JJIKIEJOOLE, item.Value.LFBGOBBCKDE));
			}
		}
	}

	private readonly AFJJOBGEIMA BLEEFOBAALA;

	private readonly Stream LBPAMEGDCPJ;

	private readonly TW KKHCLPKHDBP;

	private readonly long NJDEJDFFEJM;

	public uint ECAECFNHFOC => BLEEFOBAALA.CBMMNJHIOLH;

	public LAKDCOPGGBL(BPFEHBLMNJH EGEJNCMLFMN, long IELCECJECBE, Stream GEGLOOIDKNG)
	{
		BLEEFOBAALA = new AFJJOBGEIMA(EGEJNCMLFMN);
		NJDEJDFFEJM = IELCECJECBE;
		LBPAMEGDCPJ = GEGLOOIDKNG;
		KKHCLPKHDBP = new TW();
	}

	private void ALFNDCLBGPD(uint OFJABDAKEHP, in ICollection<T> PLDNADKNAIA)
	{
		COMGPNAFBMH(OFJABDAKEHP, in PLDNADKNAIA);
	}

	void global::JHOJNJJCJDJ<T>.COMGPNAFBMH(uint OFJABDAKEHP, in ICollection<T> PLDNADKNAIA)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ALFNDCLBGPD
		this.ALFNDCLBGPD(OFJABDAKEHP, in PLDNADKNAIA);
	}

	private void COMGPNAFBMH(uint CONEILLICCH, uint JKGKBGCPPDN, in ICollection<T> PLDNADKNAIA)
	{
		try
		{
			byte[] array = KIDNOABHEMP.GIMLDILFAEN((int)JKGKBGCPPDN);
			if (!LBPAMEGDCPJ.CanRead)
			{
				return;
			}
			LBPAMEGDCPJ.Seek(NJDEJDFFEJM, SeekOrigin.Begin);
			LBPAMEGDCPJ.Seek(CONEILLICCH, SeekOrigin.Current);
			int num = LBPAMEGDCPJ.Read(array, 0, (int)JKGKBGCPPDN);
			if (num != JKGKBGCPPDN)
			{
				throw new InvalidDataException("读到的数据长度与想要读取的数据长度不一致！读取到：" + num + " 想要：" + JKGKBGCPPDN);
			}
			KKHCLPKHDBP.GHMPEKMPECH().Clear();
			KKHCLPKHDBP.MergeFrom(array, 0, (int)JKGKBGCPPDN);
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			KIDNOABHEMP.HLEAPPGNLJL();
		}
		foreach (T item in KKHCLPKHDBP.GHMPEKMPECH())
		{
			PLDNADKNAIA.Add(item);
		}
		KKHCLPKHDBP.GHMPEKMPECH().Clear();
	}

	public uint KNDLMMIBKOD(long IHCHOJFOAAJ)
	{
		return (uint)(IHCHOJFOAAJ / BLEEFOBAALA.CBMMNJHIOLH);
	}

	public ICollection<uint> ELKOKNNLONK()
	{
		return BLEEFOBAALA.JGHOMMNALCB.Keys;
	}

	public void COMGPNAFBMH(uint OFJABDAKEHP, in ICollection<T> PLDNADKNAIA)
	{
		if (BLEEFOBAALA.JGHOMMNALCB.ContainsKey(OFJABDAKEHP))
		{
			uint item = BLEEFOBAALA.JGHOMMNALCB.get_Item(OFJABDAKEHP).Item1;
			uint item2 = BLEEFOBAALA.JGHOMMNALCB.get_Item(OFJABDAKEHP).Item2;
			COMGPNAFBMH(item, item2, in PLDNADKNAIA);
		}
	}

	public void GCOIBHGFMOC()
	{
		LBPAMEGDCPJ?.Close();
	}
}
