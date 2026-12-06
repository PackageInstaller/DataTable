using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using HT.Framework;
using UnityEngine;

internal sealed class CBEACGEMDGP
{
	[CompilerGenerated]
	private sealed class IOIPOKMKHCO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CBEACGEMDGP _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public IOIPOKMKHCO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			CBEACGEMDGP cBEACGEMDGP = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = CPGDEPAHGBP.BBMJEPKMCLM();
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				Gf2DebugManager.NEHNHKGKEHF?.debugPool.LOGCFBDBEHB(cBEACGEMDGP.BOLOFFLLGAI);
				cBEACGEMDGP.IKOPBOECAFD.Clear();
				cBEACGEMDGP.DAOMGOKOGBA.Clear();
				FAIELLLBKDO.CJGJJGGNJGO(cBEACGEMDGP.DAOMGOKOGBA);
				for (int i = 0; i < cBEACGEMDGP.DAOMGOKOGBA.Count; i++)
				{
					cBEACGEMDGP.KMLHPPAKNHP(cBEACGEMDGP.DAOMGOKOGBA.get_Item(i).transform, null);
				}
				cBEACGEMDGP.NLLOKIEIFNF = null;
				cBEACGEMDGP.BMMHDKPDNHF = false;
				return false;
			}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private Dictionary<Type, Type> HNJGHKNGEFN = new Dictionary<Type, Type>();

	private List<Type> GLKLIGAHPLD = new List<Type>();

	private List<KKJLBKHHMKJ> BOLOFFLLGAI = new List<KKJLBKHHMKJ>();

	private KKJLBKHHMKJ FCNEEOLPABP;

	private Component OAEODFALKJF;

	private List<GameObject> DAOMGOKOGBA = new List<GameObject>();

	[CompilerGenerated]
	private List<KKJLBKHHMKJ> ENMHJKGBHCJ__BackingField = new List<KKJLBKHHMKJ>();

	[CompilerGenerated]
	private List<Component> GNHAFPAMNLL__BackingField = new List<Component>();

	[CompilerGenerated]
	private EDGEICKCMLA ONCGPEKGBFC__BackingField;

	[CompilerGenerated]
	private bool AEOACBKBJME__BackingField;

	[CompilerGenerated]
	private bool BIDPLBAPKKM__BackingField;

	[CompilerGenerated]
	private string OBLNLCPEGMC__BackingField = "";

	[CompilerGenerated]
	private string EEHBIFKFLLL__BackingField = "";

	public List<KKJLBKHHMKJ> IKOPBOECAFD
	{
		[CompilerGenerated]
		get
		{
			return ENMHJKGBHCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENMHJKGBHCJ__BackingField = value;
		}
	}

	public KKJLBKHHMKJ NLLOKIEIFNF
	{
		get
		{
			return FCNEEOLPABP;
		}
		set
		{
			FCNEEOLPABP = value;
			JJOMKHOHFPL();
		}
	}

	public List<Component> OEJMCBJKCPO
	{
		[CompilerGenerated]
		get
		{
			return GNHAFPAMNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHAFPAMNLL__BackingField = value;
		}
	}

	public Component LLBOEJBNIED
	{
		get
		{
			return OAEODFALKJF;
		}
		set
		{
			if (!(OAEODFALKJF != value))
			{
				return;
			}
			OAEODFALKJF = value;
			if (JOMCFOGAKJM != null)
			{
				Gf2DebugManager.NEHNHKGKEHF.debugPool.GCKELGPBNCK(JOMCFOGAKJM);
				JOMCFOGAKJM = null;
			}
			if (OAEODFALKJF != null)
			{
				Type type = OAEODFALKJF.GetType();
				if (HNJGHKNGEFN.ContainsKey(type))
				{
					JOMCFOGAKJM = Gf2DebugManager.NEHNHKGKEHF.debugPool.JCOAMEFCCJG(HNJGHKNGEFN.get_Item(type)) as EDGEICKCMLA;
					JOMCFOGAKJM.KKGEHCPMFDC = OAEODFALKJF;
					JOMCFOGAKJM.KEINKKPOJNL();
				}
			}
		}
	}

	public EDGEICKCMLA JOMCFOGAKJM
	{
		[CompilerGenerated]
		get
		{
			return ONCGPEKGBFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONCGPEKGBFC__BackingField = value;
		}
	}

	public bool FBCGEBABNJD
	{
		[CompilerGenerated]
		get
		{
			return AEOACBKBJME__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AEOACBKBJME__BackingField = value;
		}
	}

	public bool BMMHDKPDNHF
	{
		[CompilerGenerated]
		get
		{
			return BIDPLBAPKKM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BIDPLBAPKKM__BackingField = value;
		}
	}

	public string OBPLOHMBJIO
	{
		[CompilerGenerated]
		get
		{
			return OBLNLCPEGMC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OBLNLCPEGMC__BackingField = value;
		}
	}

	public string HIMIDMFOJHB
	{
		[CompilerGenerated]
		get
		{
			return EEHBIFKFLLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EEHBIFKFLLL__BackingField = value;
		}
	}

	public void NHMGPIMICML(List<Type> NMCHHCKKFKA)
	{
		if (NMCHHCKKFKA == null)
		{
			NMCHHCKKFKA = new List<Type>();
		}
		else
		{
			NMCHHCKKFKA.Clear();
		}
		string value = HIMIDMFOJHB.ToLower();
		for (int i = 0; i < GLKLIGAHPLD.Count; i++)
		{
			if (GLKLIGAHPLD.get_Item(i).Name.ToLower().Contains(value))
			{
				NMCHHCKKFKA.Add(GLKLIGAHPLD.get_Item(i));
			}
		}
	}

	private void KMLHPPAKNHP(Transform PPJGFEAOAKE, KKJLBKHHMKJ NMMILDIJDLE)
	{
		KKJLBKHHMKJ kKJLBKHHMKJ = Gf2DebugManager.NEHNHKGKEHF.debugPool.JCOAMEFCCJG<KKJLBKHHMKJ>();
		kKJLBKHHMKJ.KKGEHCPMFDC = PPJGFEAOAKE.gameObject;
		kKJLBKHHMKJ.MOLMKCBPIAH = PPJGFEAOAKE.gameObject.name;
		kKJLBKHHMKJ.MPGDGALNHOB = LayerMask.LayerToName(PPJGFEAOAKE.gameObject.layer);
		kKJLBKHHMKJ.MJKGBIBNEHC = NMMILDIJDLE;
		BOLOFFLLGAI.Add(kKJLBKHHMKJ);
		if (kKJLBKHHMKJ.MJKGBIBNEHC != null)
		{
			kKJLBKHHMKJ.MJKGBIBNEHC.DPOGGFKLJLI.Add(kKJLBKHHMKJ);
		}
		else
		{
			IKOPBOECAFD.Add(kKJLBKHHMKJ);
		}
		for (int i = 0; i < PPJGFEAOAKE.childCount; i++)
		{
			KMLHPPAKNHP(PPJGFEAOAKE.GetChild(i), kKJLBKHHMKJ);
		}
	}

	private void JJOMKHOHFPL()
	{
		OEJMCBJKCPO.Clear();
		if (NLLOKIEIFNF != null && (bool)NLLOKIEIFNF.KKGEHCPMFDC)
		{
			NLLOKIEIFNF.KKGEHCPMFDC.GetComponents(OEJMCBJKCPO);
		}
		LLBOEJBNIED = null;
		FBCGEBABNJD = false;
	}

	public void KNHPDIOIFFO(List<KKJLBKHHMKJ> PKJCAOOLNJG)
	{
		if (PKJCAOOLNJG == null)
		{
			PKJCAOOLNJG = new List<KKJLBKHHMKJ>();
		}
		else
		{
			PKJCAOOLNJG.Clear();
		}
		if (OBPLOHMBJIO == "")
		{
			BMMHDKPDNHF = false;
			return;
		}
		BMMHDKPDNHF = true;
		string value = OBPLOHMBJIO.ToLower();
		for (int i = 0; i < BOLOFFLLGAI.Count; i++)
		{
			if (BOLOFFLLGAI.get_Item(i).MOLMKCBPIAH.ToLower().Contains(value))
			{
				PKJCAOOLNJG.Add(BOLOFFLLGAI.get_Item(i));
			}
		}
	}

	[IteratorStateMachine(typeof(IOIPOKMKHCO))]
	private IEnumerator MMNLDMCGBJA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IOIPOKMKHCO(0)
		{
			_003C_003E4__this = this
		};
	}

	public CBEACGEMDGP()
	{
		Type typeFromHandle = typeof(EDGEICKCMLA);
		List<Type> list = MKMJBDFNACA.CFNACJKIFJE();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).IsSubclassOf(typeFromHandle))
			{
				LEOAGHJNHIB customAttribute = list.get_Item(i).GetCustomAttribute<LEOAGHJNHIB>();
				if (customAttribute != null)
				{
					HNJGHKNGEFN.Add(customAttribute.HMANFAKHFAB, list.get_Item(i));
				}
			}
		}
		typeFromHandle = typeof(Component);
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j).IsSubclassOf(typeFromHandle))
			{
				GLKLIGAHPLD.Add(list.get_Item(j));
			}
		}
	}

	public void OOBMAFNFHCM()
	{
		Gf2DebugManager.NEHNHKGKEHF.StartCoroutine(MMNLDMCGBJA());
	}
}
