using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

internal sealed class ILGCDGNEIGJ : global::MMAJNENNFBA<ILGCDGNEIGJ>, KPJIMPGAOJE
{
	private sealed class IAGAMJDIDLG : global::JMOPPNCAMMC<OOMFLOCAMNN>, IDisposable
	{
		private readonly JEIIOKEBBGE AFIFFIHBMCI;

		private OOMFLOCAMNN KLOGPOEBPNN;

		private FileStream GFFALHNLAIH;

		private int JLGJAECJKAB;

		private float AMBHKNMEEOP;

		private long BOFILEDJCAN;

		private long PHODIAPJDPF;

		private long DOOGFODNCDJ;

		private bool LOALNFOHCMF;

		public Action<IAGAMJDIDLG> EBMPJMLLHKL;

		public Action<IAGAMJDIDLG, int, int> LLOJODIFIML;

		public Action<IAGAMJDIDLG, long> HHAFGLIFGCK;

		public Action<IAGAMJDIDLG, string> FPMGMLAONBG;

		public Action<IAGAMJDIDLG, ulong> GHHOANBIFCI;

		public OOMFLOCAMNN LKENPCMGGMN => KLOGPOEBPNN;

		public float IMEJIFAKFHK => AMBHKNMEEOP;

		public long AJEBOHPBJHL => BOFILEDJCAN;

		public long HOLNDDGENCM => PHODIAPJDPF;

		public long IKEMJHFGGOA => BOFILEDJCAN + PHODIAPJDPF;

		public long IJLIDAKCBNB => DOOGFODNCDJ;

		private void JEIHGIBKGHG(object KLEKEKBHFIK, IGMJLBGCOEB ILCDDLDDHCM)
		{
			AMBHKNMEEOP = 0f;
			PHODIAPJDPF = ILCDDLDDHCM.LFBGOBBCKDE;
			if (DOOGFODNCDJ != IKEMJHFGGOA)
			{
				throw new Exception("Internal download error.");
			}
			AFIFFIHBMCI.Reset();
			GFFALHNLAIH.Close();
			GFFALHNLAIH = null;
			if (File.Exists(KLOGPOEBPNN.PEFFNNBHGIJ))
			{
				File.Delete(KLOGPOEBPNN.PEFFNNBHGIJ);
			}
			try
			{
				File.Move($"{KLOGPOEBPNN.PEFFNNBHGIJ}.download", KLOGPOEBPNN.PEFFNNBHGIJ);
				KLOGPOEBPNN.OFCHBADIANN = IHDHNOBKBPA.Done;
				if (HHAFGLIFGCK != null)
				{
					HHAFGLIFGCK(this, ILCDDLDDHCM.LFBGOBBCKDE);
				}
				KLOGPOEBPNN.JKPOJKJHLAM = true;
			}
			catch (Exception ex)
			{
				Debug.LogError(" Download MoveFileFailed " + ex.Message + " FilePath " + KLOGPOEBPNN?.PEFFNNBHGIJ);
				if (KLOGPOEBPNN != null)
				{
					KLOGPOEBPNN.OFCHBADIANN = IHDHNOBKBPA.Error;
					KLOGPOEBPNN.JKPOJKJHLAM = true;
				}
				if (FPMGMLAONBG != null)
				{
					FPMGMLAONBG(this, ex.Message);
				}
			}
		}

		public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
		{
			if (KLOGPOEBPNN.OFCHBADIANN == IHDHNOBKBPA.Doing)
			{
				AMBHKNMEEOP += AANEOANGHGB;
				if (AMBHKNMEEOP >= KLOGPOEBPNN.EGGNJHAPOBA)
				{
					KLHLLJHNCOG kLHLLJHNCOG = KLHLLJHNCOG.CPHAJOBJLKL(JEOJONGENJF: false, "Timeout");
					IKGIOPICKAC(this, kLHLLJHNCOG);
					global::CBJBMMNFNCJ<KLHLLJHNCOG>.ReleaseGlobal(kLHLLJHNCOG);
				}
			}
		}

		private void FKBEHNIDJED(bool IHBJCAIGINM)
		{
			if (!LOALNFOHCMF)
			{
				if (IHBJCAIGINM && GFFALHNLAIH != null)
				{
					GFFALHNLAIH.Dispose();
					GFFALHNLAIH = null;
				}
				LOALNFOHCMF = true;
			}
		}

		public IAGAMJDIDLG(JEIIOKEBBGE PJAHPHBDFHP)
		{
			if (PJAHPHBDFHP == null)
			{
				throw new Exception("Download agent helper is invalid.");
			}
			AFIFFIHBMCI = PJAHPHBDFHP;
			KLOGPOEBPNN = null;
			GFFALHNLAIH = null;
			JLGJAECJKAB = 0;
			AMBHKNMEEOP = 0f;
			BOFILEDJCAN = 0L;
			PHODIAPJDPF = 0L;
			DOOGFODNCDJ = 0L;
			LOALNFOHCMF = false;
			EBMPJMLLHKL = null;
			LLOJODIFIML = null;
			HHAFGLIFGCK = null;
			FPMGMLAONBG = null;
			GHHOANBIFCI = null;
		}

		public void GGMBBFPLMHH()
		{
			AFIFFIHBMCI.Reset();
			if (GFFALHNLAIH != null)
			{
				GFFALHNLAIH.Close();
				GFFALHNLAIH = null;
			}
			KLOGPOEBPNN = null;
			JLGJAECJKAB = 0;
			AMBHKNMEEOP = 0f;
			BOFILEDJCAN = 0L;
			PHODIAPJDPF = 0L;
			DOOGFODNCDJ = 0L;
		}

		private void JFJPJHNKLKK(object KLEKEKBHFIK, OIIOOCLPNGE ILCDDLDDHCM)
		{
			GHHOANBIFCI?.Invoke(this, ILCDDLDDHCM.EEMEEELJBMN);
		}

		private void CDJKDBPNCCE(object KLEKEKBHFIK, PHJLEMOKLFM ILCDDLDDHCM)
		{
			AMBHKNMEEOP = 0f;
			PHODIAPJDPF += ILCDDLDDHCM.MMHKHFFABBP;
			if (LLOJODIFIML != null)
			{
				LLOJODIFIML(this, ILCDDLDDHCM.MMHKHFFABBP, ILCDDLDDHCM.KIHBECLLEMO);
			}
		}

		public void Dispose()
		{
			FKBEHNIDJED(IHBJCAIGINM: true);
			GC.SuppressFinalize(this);
		}

		private void IKGIOPICKAC(object KLEKEKBHFIK, KLHLLJHNCOG ILCDDLDDHCM)
		{
			AFIFFIHBMCI.Reset();
			if (GFFALHNLAIH != null)
			{
				GFFALHNLAIH.Close();
				GFFALHNLAIH = null;
			}
			if (ILCDDLDDHCM.AGJIBLPKCBD)
			{
				File.Delete($"{KLOGPOEBPNN.PEFFNNBHGIJ}.download");
			}
			KLOGPOEBPNN.OFCHBADIANN = IHDHNOBKBPA.Error;
			if (FPMGMLAONBG != null)
			{
				FPMGMLAONBG(this, ILCDDLDDHCM.HLJNMHALGDL);
			}
			KLOGPOEBPNN.JKPOJKJHLAM = true;
		}

		private void OCEEFEODANM(object KLEKEKBHFIK, OCJLJOOBCMH ILCDDLDDHCM)
		{
			AMBHKNMEEOP = 0f;
			try
			{
				GFFALHNLAIH.Write(ILCDDLDDHCM.DEFJLDNALDG(), ILCDDLDDHCM.ADFJIOPPCGK, ILCDDLDDHCM.LFBGOBBCKDE);
				JLGJAECJKAB += ILCDDLDDHCM.LFBGOBBCKDE;
				DOOGFODNCDJ += ILCDDLDDHCM.LFBGOBBCKDE;
				if (JLGJAECJKAB >= KLOGPOEBPNN.GDBOIIBNCHN)
				{
					GFFALHNLAIH.Flush();
					JLGJAECJKAB = 0;
				}
			}
			catch (Exception ex)
			{
				KLHLLJHNCOG kLHLLJHNCOG = KLHLLJHNCOG.CPHAJOBJLKL(JEOJONGENJF: false, ex.ToString());
				IKGIOPICKAC(this, kLHLLJHNCOG);
				global::CBJBMMNFNCJ<KLHLLJHNCOG>.ReleaseGlobal(kLHLLJHNCOG);
			}
		}

		public GCDOLADALPJ Start(OOMFLOCAMNN CALAGKJPPDG)
		{
			if (CALAGKJPPDG == null)
			{
				throw new Exception("Task is invalid.");
			}
			KLOGPOEBPNN = CALAGKJPPDG;
			KLOGPOEBPNN.OFCHBADIANN = IHDHNOBKBPA.Doing;
			string path = $"{KLOGPOEBPNN.PEFFNNBHGIJ}.download";
			try
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				if (File.Exists(path))
				{
					GFFALHNLAIH = File.OpenWrite(path);
					GFFALHNLAIH.Seek(0L, SeekOrigin.End);
					BOFILEDJCAN = (DOOGFODNCDJ = GFFALHNLAIH.Length);
					PHODIAPJDPF = 0L;
				}
				else
				{
					string directoryName = Path.GetDirectoryName(KLOGPOEBPNN.PEFFNNBHGIJ);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					GFFALHNLAIH = new FileStream(path, FileMode.Create, FileAccess.Write);
					BOFILEDJCAN = (DOOGFODNCDJ = (PHODIAPJDPF = 0L));
				}
				if (EBMPJMLLHKL != null)
				{
					EBMPJMLLHKL(this);
				}
				if (BOFILEDJCAN > 0)
				{
					AFIFFIHBMCI.GAOJNBHMPMH(KLOGPOEBPNN.AADOJKPGIEE, BOFILEDJCAN, KLOGPOEBPNN.CEGOMBCLFEM);
				}
				else
				{
					AFIFFIHBMCI.GAOJNBHMPMH(KLOGPOEBPNN.AADOJKPGIEE, KLOGPOEBPNN.CEGOMBCLFEM);
				}
				return GCDOLADALPJ.CanResume;
			}
			catch (Exception ex)
			{
				KLHLLJHNCOG kLHLLJHNCOG = KLHLLJHNCOG.CPHAJOBJLKL(JEOJONGENJF: false, ex.ToString());
				IKGIOPICKAC(this, kLHLLJHNCOG);
				global::CBJBMMNFNCJ<KLHLLJHNCOG>.ReleaseGlobal(kLHLLJHNCOG);
				return GCDOLADALPJ.UnknownError;
			}
		}

		public void NPDMGKJOMDO()
		{
			AFIFFIHBMCI.IMFEFNAGION += OCEEFEODANM;
			AFIFFIHBMCI.EDDCKLJMIFH += CDJKDBPNCCE;
			AFIFFIHBMCI.IJDBEALOHKD += JEIHGIBKGHG;
			AFIFFIHBMCI.EEMDLLJNNNE += IKGIOPICKAC;
			AFIFFIHBMCI.LOAFKJHILJH += JFJPJHNKLKK;
		}

		public void KDJGOAOGOLM()
		{
			Dispose();
			AFIFFIHBMCI.IMFEFNAGION -= OCEEFEODANM;
			AFIFFIHBMCI.EDDCKLJMIFH -= CDJKDBPNCCE;
			AFIFFIHBMCI.IJDBEALOHKD -= JEIHGIBKGHG;
			AFIFFIHBMCI.EEMDLLJNNNE -= IKGIOPICKAC;
			AFIFFIHBMCI.LOAFKJHILJH -= JFJPJHNKLKK;
		}
	}

	private sealed class NKKBJPHHPGP
	{
		private sealed class ACBMFLNHGBE : MHENBDMLMAE
		{
			private long NKBLDHPBAMG;

			private float IDAAJLPDOPO;

			public long MMHKHFFABBP => NKBLDHPBAMG;

			public float CBNNDHEFEFE => IDAAJLPDOPO;

			public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
			{
				IDAAJLPDOPO += AANEOANGHGB;
			}

			public ACBMFLNHGBE()
			{
				NKBLDHPBAMG = 0L;
				IDAAJLPDOPO = 0f;
			}

			public void Clear()
			{
				NKBLDHPBAMG = 0L;
				IDAAJLPDOPO = 0f;
			}

			public void BCGKGPJBBJN(int PNCBNJPMABF)
			{
				NKBLDHPBAMG += PNCBNJPMABF;
			}

			public static ACBMFLNHGBE CPHAJOBJLKL()
			{
				return global::CBJBMMNFNCJ<ACBMFLNHGBE>.BPNNBLKPKGL();
			}
		}

		private readonly global::LJKDKJLMENA<ACBMFLNHGBE> DJLKMIJOPCF;

		private float JLDMAGOLFAG;

		private float IFBBLDNPDEK;

		private float MCIOPHHEFCD;

		private float NKMHDIFLPJL;

		private float HANPKNHMLMP;

		private float IGGDBIKNBJD;

		public float PPOFNKALPOG
		{
			get
			{
				return JLDMAGOLFAG;
			}
			set
			{
				if (value <= 0f)
				{
					throw new Exception("Update interval is invalid.");
				}
				JLDMAGOLFAG = value;
				GGMBBFPLMHH();
			}
		}

		public float ANILLIKPLHH
		{
			get
			{
				return IFBBLDNPDEK;
			}
			set
			{
				if (value <= 0f)
				{
					throw new Exception("Record interval is invalid.");
				}
				IFBBLDNPDEK = value;
				GGMBBFPLMHH();
			}
		}

		public float BLNIDDBNDBF => MCIOPHHEFCD;

		public void FEAPGJMBCAO(int PNCBNJPMABF)
		{
			if (PNCBNJPMABF <= 0)
			{
				return;
			}
			ACBMFLNHGBE aCBMFLNHGBE = null;
			if (DJLKMIJOPCF.PLOJGEPEHHL > 0)
			{
				aCBMFLNHGBE = DJLKMIJOPCF.PLMDONKADHH.Value;
				if (long.MaxValue - aCBMFLNHGBE.MMHKHFFABBP > PNCBNJPMABF)
				{
					aCBMFLNHGBE.BCGKGPJBBJN(PNCBNJPMABF);
					return;
				}
			}
			aCBMFLNHGBE = ACBMFLNHGBE.CPHAJOBJLKL();
			aCBMFLNHGBE.BCGKGPJBBJN(PNCBNJPMABF);
			DJLKMIJOPCF.FKPMEJDGPIH(aCBMFLNHGBE);
		}

		public void KDJGOAOGOLM()
		{
			GGMBBFPLMHH();
		}

		public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
		{
			if (DJLKMIJOPCF.PLOJGEPEHHL <= 0)
			{
				IGGDBIKNBJD += AANEOANGHGB;
				if (IGGDBIKNBJD > JLDMAGOLFAG)
				{
					MCIOPHHEFCD = 0f;
				}
				return;
			}
			IGGDBIKNBJD = 0f;
			NKMHDIFLPJL += AANEOANGHGB;
			HANPKNHMLMP -= AANEOANGHGB;
			if (!(HANPKNHMLMP <= 0f))
			{
				return;
			}
			long num = 0L;
			using (global::LJKDKJLMENA<ACBMFLNHGBE>.FNNIBMPKKIH fNNIBMPKKIH = DJLKMIJOPCF.GGGLCIHLBOA())
			{
				while (fNNIBMPKKIH.MoveNext())
				{
					ACBMFLNHGBE current = fNNIBMPKKIH.CPBCCELOMJJ;
					num += current.MMHKHFFABBP;
				}
			}
			MCIOPHHEFCD = ((NKMHDIFLPJL > 0f) ? ((float)num / NKMHDIFLPJL) : 0f);
			NKMHDIFLPJL = 0f;
			HANPKNHMLMP = JLDMAGOLFAG;
			while (DJLKMIJOPCF.PLOJGEPEHHL > 0)
			{
				global::CBJBMMNFNCJ<ACBMFLNHGBE>.ReleaseGlobal(DJLKMIJOPCF.AMIMBJODCHH.Value);
				DJLKMIJOPCF.EGPBIHMKMNJ();
			}
		}

		private void GGMBBFPLMHH()
		{
			DJLKMIJOPCF.Clear();
			MCIOPHHEFCD = 0f;
			NKMHDIFLPJL = 0f;
			HANPKNHMLMP = 0f;
			IGGDBIKNBJD = 0f;
		}

		public NKKBJPHHPGP(float EGLHMKOGCCI, float LFMOLNKBOPB)
		{
			if (EGLHMKOGCCI <= 0f)
			{
				throw new Exception("Update interval is invalid.");
			}
			if (LFMOLNKBOPB <= 0f)
			{
				throw new Exception("Record interval is invalid.");
			}
			DJLKMIJOPCF = new global::LJKDKJLMENA<ACBMFLNHGBE>();
			JLDMAGOLFAG = EGLHMKOGCCI;
			IFBBLDNPDEK = LFMOLNKBOPB;
			GGMBBFPLMHH();
		}
	}

	private sealed class OOMFLOCAMNN : AANOKGAHDPC
	{
		private static int KBFLFMFOJDA;

		private IHDHNOBKBPA GKDNDEJBHCE;

		private string PPPLFACCJBI;

		private string LDEPKAKBCPD;

		private int LPNCCBPCCHK;

		private float DMPFIDGLKLD;

		public IHDHNOBKBPA OFCHBADIANN
		{
			get
			{
				return GKDNDEJBHCE;
			}
			set
			{
				GKDNDEJBHCE = value;
			}
		}

		public string PEFFNNBHGIJ
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 243 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		public string AADOJKPGIEE => LDEPKAKBCPD;

		public int GDBOIIBNCHN => LPNCCBPCCHK;

		public float EGGNJHAPOBA => DMPFIDGLKLD;

		public override string CBKAMNBKFLA
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 243 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override void Clear()
		{
			base.Clear();
			GKDNDEJBHCE = IHDHNOBKBPA.Todo;
			PPPLFACCJBI = null;
			LDEPKAKBCPD = null;
			LPNCCBPCCHK = 0;
			DMPFIDGLKLD = 0f;
		}

		public OOMFLOCAMNN()
		{
			GKDNDEJBHCE = IHDHNOBKBPA.Todo;
			PPPLFACCJBI = null;
			LDEPKAKBCPD = null;
			LPNCCBPCCHK = 0;
			DMPFIDGLKLD = 0f;
		}

		public static OOMFLOCAMNN CPHAJOBJLKL(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, int OFEAMDIDEMG, int MEMLPBBJAHH, float INPHPHODBMF, object LCHDHKPOFMB)
		{
			OOMFLOCAMNN oOMFLOCAMNN = global::CBJBMMNFNCJ<OOMFLOCAMNN>.BPNNBLKPKGL();
			oOMFLOCAMNN.NPDMGKJOMDO(++KBFLFMFOJDA, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
			oOMFLOCAMNN.PPPLFACCJBI = GIEGOFCNHIO;
			oOMFLOCAMNN.LDEPKAKBCPD = BACMMHGFDBC;
			oOMFLOCAMNN.LPNCCBPCCHK = MEMLPBBJAHH;
			oOMFLOCAMNN.DMPFIDGLKLD = INPHPHODBMF;
			return oOMFLOCAMNN;
		}
	}

	private enum IHDHNOBKBPA : byte
	{
		Todo,
		Doing,
		Done,
		Error
	}

	private const int GOMLPCLGDHF = 1048576;

	private readonly global::FHEBPJKPDNP<OOMFLOCAMNN> KBCHMPNNCGD;

	private readonly NKKBJPHHPGP IEJCBHHIMIA;

	private int LPNCCBPCCHK;

	private float DMPFIDGLKLD;

	private EventHandler<CDJHLGGEBIP> CNNDIEBHMHH;

	private EventHandler<OKFFFBBGEJI> DINNCEIMIEL;

	private EventHandler<KKLHGHOHIFL> GEBINCFBLNH;

	private EventHandler<ADFCBOHJHDB> EKHHOFPGBKP;

	private EventHandler<CMJHCBNFFAF> JGJAKAEIDFC;

	public bool FPHPIGPBFAB
	{
		get
		{
			return KBCHMPNNCGD.FPHPIGPBFAB;
		}
		set
		{
			KBCHMPNNCGD.FPHPIGPBFAB = value;
		}
	}

	public int CCHACPDJAHA => KBCHMPNNCGD.CCHACPDJAHA;

	public int NEBELKGMPEN => KBCHMPNNCGD.NEBELKGMPEN;

	public int CNJBKOHPDLE => KBCHMPNNCGD.CNJBKOHPDLE;

	public int EDJCOFCECBL => KBCHMPNNCGD.EDJCOFCECBL;

	public int GDBOIIBNCHN
	{
		get
		{
			return LPNCCBPCCHK;
		}
		set
		{
			LPNCCBPCCHK = value;
		}
	}

	public float EGGNJHAPOBA
	{
		get
		{
			return DMPFIDGLKLD;
		}
		set
		{
			DMPFIDGLKLD = value;
		}
	}

	public float BLNIDDBNDBF => IEJCBHHIMIA.BLNIDDBNDBF;

	public event EventHandler<CDJHLGGEBIP> HACEEOIOGIE
	{
		add
		{
			CNNDIEBHMHH = (EventHandler<CDJHLGGEBIP>)Delegate.Combine(CNNDIEBHMHH, value);
		}
		remove
		{
			CNNDIEBHMHH = (EventHandler<CDJHLGGEBIP>)Delegate.Remove(CNNDIEBHMHH, value);
		}
	}

	public event EventHandler<OKFFFBBGEJI> JLJIONOJOGA
	{
		add
		{
			DINNCEIMIEL = (EventHandler<OKFFFBBGEJI>)Delegate.Combine(DINNCEIMIEL, value);
		}
		remove
		{
			DINNCEIMIEL = (EventHandler<OKFFFBBGEJI>)Delegate.Remove(DINNCEIMIEL, value);
		}
	}

	public event EventHandler<KKLHGHOHIFL> NNJJDFBCCEI
	{
		add
		{
			GEBINCFBLNH = (EventHandler<KKLHGHOHIFL>)Delegate.Combine(GEBINCFBLNH, value);
		}
		remove
		{
			GEBINCFBLNH = (EventHandler<KKLHGHOHIFL>)Delegate.Remove(GEBINCFBLNH, value);
		}
	}

	public event EventHandler<ADFCBOHJHDB> CNIJGMKKHJH
	{
		add
		{
			EKHHOFPGBKP = (EventHandler<ADFCBOHJHDB>)Delegate.Combine(EKHHOFPGBKP, value);
		}
		remove
		{
			EKHHOFPGBKP = (EventHandler<ADFCBOHJHDB>)Delegate.Remove(EKHHOFPGBKP, value);
		}
	}

	public event EventHandler<CMJHCBNFFAF> DNMJDHLJMCL
	{
		add
		{
			JGJAKAEIDFC = (EventHandler<CMJHCBNFFAF>)Delegate.Combine(JGJAKAEIDFC, value);
		}
		remove
		{
			JGJAKAEIDFC = (EventHandler<CMJHCBNFFAF>)Delegate.Remove(JGJAKAEIDFC, value);
		}
	}

	private void MFHAEBFKDOA(IAGAMJDIDLG KLEKEKBHFIK, string MMIMCGDGAMJ)
	{
		if (EKHHOFPGBKP != null)
		{
			ADFCBOHJHDB aDFCBOHJHDB = ADFCBOHJHDB.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.PEFFNNBHGIJ, KLEKEKBHFIK.LKENPCMGGMN.AADOJKPGIEE, MMIMCGDGAMJ, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			EKHHOFPGBKP(this, aDFCBOHJHDB);
			global::CBJBMMNFNCJ<ADFCBOHJHDB>.ReleaseGlobal(aDFCBOHJHDB);
		}
	}

	public void FBMKMBOPCIP(List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		KBCHMPNNCGD.EHLEFKCKCFL(JNPKKNPHAOK);
	}

	private void GKAMOIGGCIJ(IAGAMJDIDLG KLEKEKBHFIK, long JKGKBGCPPDN)
	{
		if (GEBINCFBLNH != null)
		{
			KKLHGHOHIFL kKLHGHOHIFL = KKLHGHOHIFL.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.PEFFNNBHGIJ, KLEKEKBHFIK.LKENPCMGGMN.AADOJKPGIEE, KLEKEKBHFIK.IKEMJHFGGOA, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			GEBINCFBLNH(this, kKLHGHOHIFL);
			global::CBJBMMNFNCJ<KKLHGHOHIFL>.ReleaseGlobal(kKLHGHOHIFL);
		}
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, 0, null);
	}

	public AEMBFNBBPAN[] FBMKMBOPCIP()
	{
		return KBCHMPNNCGD.EHLEFKCKCFL();
	}

	internal void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		KBCHMPNNCGD.Update(LPEDLCHNPJK, AANEOANGHGB);
		IEJCBHHIMIA.Update(LPEDLCHNPJK, AANEOANGHGB);
	}

	public int HEBJNMCDOEL()
	{
		return KBCHMPNNCGD.PBDLLOJCFCK();
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	public AEMBFNBBPAN[] NPCONIBCHJN(string LCHEENAAGGA)
	{
		return KBCHMPNNCGD.AHDIOGBBOHK(LCHEENAAGGA);
	}

	private void LNFDKGJBIHA(IAGAMJDIDLG KLEKEKBHFIK)
	{
		if (CNNDIEBHMHH != null)
		{
			CDJHLGGEBIP cDJHLGGEBIP = CDJHLGGEBIP.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.PEFFNNBHGIJ, KLEKEKBHFIK.LKENPCMGGMN.AADOJKPGIEE, KLEKEKBHFIK.IKEMJHFGGOA, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			CNNDIEBHMHH(this, cDJHLGGEBIP);
			global::CBJBMMNFNCJ<CDJHLGGEBIP>.ReleaseGlobal(cDJHLGGEBIP);
		}
	}

	public void ANKIIFHCDOD(JEIIOKEBBGE PJAHPHBDFHP)
	{
		IAGAMJDIDLG iAGAMJDIDLG = new IAGAMJDIDLG(PJAHPHBDFHP);
		iAGAMJDIDLG.EBMPJMLLHKL = (Action<IAGAMJDIDLG>)Delegate.Combine(iAGAMJDIDLG.EBMPJMLLHKL, new Action<IAGAMJDIDLG>(LNFDKGJBIHA));
		iAGAMJDIDLG.LLOJODIFIML = (Action<IAGAMJDIDLG, int, int>)Delegate.Combine(iAGAMJDIDLG.LLOJODIFIML, new Action<IAGAMJDIDLG, int, int>(IFADMLGAENM));
		iAGAMJDIDLG.HHAFGLIFGCK = (Action<IAGAMJDIDLG, long>)Delegate.Combine(iAGAMJDIDLG.HHAFGLIFGCK, new Action<IAGAMJDIDLG, long>(GKAMOIGGCIJ));
		iAGAMJDIDLG.FPMGMLAONBG = (Action<IAGAMJDIDLG, string>)Delegate.Combine(iAGAMJDIDLG.FPMGMLAONBG, new Action<IAGAMJDIDLG, string>(MFHAEBFKDOA));
		iAGAMJDIDLG.GHHOANBIFCI = (Action<IAGAMJDIDLG, ulong>)Delegate.Combine(iAGAMJDIDLG.GHHOANBIFCI, new Action<IAGAMJDIDLG, ulong>(HKJNPCCPLOD));
		KBCHMPNNCGD.OPLAECLMDKP(iAGAMJDIDLG);
	}

	private void IFADMLGAENM(IAGAMJDIDLG KLEKEKBHFIK, int PNCBNJPMABF, int CJKIMHCCNEJ)
	{
		IEJCBHHIMIA.FEAPGJMBCAO(PNCBNJPMABF);
		if (DINNCEIMIEL != null)
		{
			OKFFFBBGEJI oKFFFBBGEJI = OKFFFBBGEJI.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.PEFFNNBHGIJ, KLEKEKBHFIK.LKENPCMGGMN.AADOJKPGIEE, KLEKEKBHFIK.IKEMJHFGGOA, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM, CJKIMHCCNEJ);
			DINNCEIMIEL(this, oKFFFBBGEJI);
			global::CBJBMMNFNCJ<OKFFFBBGEJI>.ReleaseGlobal(oKFFFBBGEJI);
		}
	}

	public bool DAFGLBMLMBJ(int NGKNEEBMAAD)
	{
		return KBCHMPNNCGD.BKBJEAIKDHC(NGKNEEBMAAD);
	}

	public int PMFKAGHFOLJ(string LCHEENAAGGA)
	{
		return KBCHMPNNCGD.JDOKDMGBLAC(LCHEENAAGGA);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, int OFEAMDIDEMG)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, OFEAMDIDEMG, null);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		if (string.IsNullOrEmpty(GIEGOFCNHIO))
		{
			throw new Exception("Download path is invalid.");
		}
		if (string.IsNullOrEmpty(BACMMHGFDBC))
		{
			throw new Exception("Download uri is invalid.");
		}
		if (CCHACPDJAHA <= 0)
		{
			throw new Exception("You must add download agent first.");
		}
		OOMFLOCAMNN oOMFLOCAMNN = OOMFLOCAMNN.CPHAJOBJLKL(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, OFEAMDIDEMG, LPNCCBPCCHK, DMPFIDGLKLD, LCHDHKPOFMB);
		KBCHMPNNCGD.HELKFDBANBP(oOMFLOCAMNN);
		return oOMFLOCAMNN.ADKKCCMNPCJ;
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		Update(Time.deltaTime, Time.unscaledDeltaTime);
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, 0, null);
	}

	private void HKJNPCCPLOD(IAGAMJDIDLG KLEKEKBHFIK, ulong HHFIJDBABGB)
	{
		if (JGJAKAEIDFC != null)
		{
			CMJHCBNFFAF cMJHCBNFFAF = CMJHCBNFFAF.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.PEFFNNBHGIJ, KLEKEKBHFIK.LKENPCMGGMN.AADOJKPGIEE, HHFIJDBABGB, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			JGJAKAEIDFC(this, cMJHCBNFFAF);
			global::CBJBMMNFNCJ<CMJHCBNFFAF>.ReleaseGlobal(cMJHCBNFFAF);
		}
	}

	public void NPCONIBCHJN(string LCHEENAAGGA, List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		KBCHMPNNCGD.AHDIOGBBOHK(LCHEENAAGGA, JNPKKNPHAOK);
	}

	public ILGCDGNEIGJ()
	{
		KBCHMPNNCGD = new global::FHEBPJKPDNP<OOMFLOCAMNN>();
		IEJCBHHIMIA = new NKKBJPHHPGP(1f, 10f);
		LPNCCBPCCHK = 1048576;
		DMPFIDGLKLD = 30f;
		CNNDIEBHMHH = null;
		DINNCEIMIEL = null;
		GEBINCFBLNH = null;
		EKHHOFPGBKP = null;
		JGJAKAEIDFC = null;
	}

	public AEMBFNBBPAN EBHEINDKDOK(int NGKNEEBMAAD)
	{
		return KBCHMPNNCGD.LOPKELKDMIC(NGKNEEBMAAD);
	}

	internal void KDJGOAOGOLM()
	{
		KBCHMPNNCGD.KDJGOAOGOLM();
		IEJCBHHIMIA.KDJGOAOGOLM();
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		KDJGOAOGOLM();
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
	}

	public int JNPPBAGDHKA(string GIEGOFCNHIO, string BACMMHGFDBC, object LCHDHKPOFMB)
	{
		return JNPPBAGDHKA(GIEGOFCNHIO, BACMMHGFDBC, null, 0, LCHDHKPOFMB);
	}
}
