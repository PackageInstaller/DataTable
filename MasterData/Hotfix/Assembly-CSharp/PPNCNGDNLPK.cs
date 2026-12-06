using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PPNCNGDNLPK
{
	[CompilerGenerated]
	private sealed class NLFJNNNLPAO
	{
		public PPNCNGDNLPK _003C_003E4__this;

		public Type type;

		public FIBLGIKNEMA fixTypeCheck;

		public NLFJNNNLPAO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool BNCADEDLLCM(IntPtr L, int idx)
		{
			if (HPOICJENMAH.KFCLOMNCKBK(L, idx) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				object obj = _003C_003E4__this.AMAAGLKOCEL.AAHLDFILEFH(L, idx);
				if (obj != null)
				{
					return this.type.IsAssignableFrom(obj.GetType());
				}
				Type type = _003C_003E4__this.AMAAGLKOCEL.PKKHKAKMALM(L, idx);
				if (type != null)
				{
					return this.type.IsAssignableFrom(type);
				}
			}
			return false;
		}

		internal bool NDIMAOPDHCL(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.KJPICIIOLOE(L, idx) && !HPOICJENMAH.LPIJFALJKCK(L, idx))
			{
				return fixTypeCheck(L, idx);
			}
			return true;
		}

		internal bool PKDEJLBFPCL(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return fixTypeCheck(L, idx);
			}
			return true;
		}

		internal bool ANJJAAADICP(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.KJPICIIOLOE(L, idx) && !HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return fixTypeCheck(L, idx);
			}
			return true;
		}

		internal bool OGGMLGJGMLB(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.KJPICIIOLOE(L, idx) && !HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return fixTypeCheck(L, idx);
			}
			return true;
		}

		internal bool KJODICDBFDO(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.KJPICIIOLOE(L, idx))
			{
				return fixTypeCheck(L, idx);
			}
			return true;
		}

		internal bool PDBFFPNAGHH(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.KJPICIIOLOE(L, idx) && !HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return fixTypeCheck(L, idx);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class JHNJEKLICDC
	{
		public FIBLGIKNEMA oc;

		internal bool ANPLAALDOJD(IntPtr L, int idx)
		{
			if (!HPOICJENMAH.KJPICIIOLOE(L, idx))
			{
				return oc(L, idx);
			}
			return true;
		}

		public JHNJEKLICDC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Dictionary<Type, FIBLGIKNEMA> ILFNCMGHOHF = new Dictionary<Type, FIBLGIKNEMA>();

	private BOBHLFMFMNG AMAAGLKOCEL;

	private bool HHCMGIBGKPH(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TBOOLEAN;
	}

	private bool CPAAJLNNKIH(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) != FMPPFHIOMEA.LUA_TSTRING && !HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, OGDJMLEPNMA))
		{
			if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				return AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA) is byte[];
			}
			return false;
		}
		return true;
	}

	private bool NKOAFPPADBO(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (!HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, OGDJMLEPNMA) && !HPOICJENMAH.ONKCLEDLDDM(KAMIBMCMPJA, OGDJMLEPNMA))
		{
			if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				return AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA) is LACJHPEEBJD;
			}
			return false;
		}
		return true;
	}

	public FIBLGIKNEMA JNDHJDKPDEO(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB.IsByRef)
		{
			PAPJDGEPNMB = PAPJDGEPNMB.GetElementType();
		}
		Type underlyingType = Nullable.GetUnderlyingType(PAPJDGEPNMB);
		if (underlyingType != null)
		{
			return BJNLNPMMFKI(JNDHJDKPDEO(underlyingType));
		}
		if (!ILFNCMGHOHF.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value = CPNNKOMPOFJ(PAPJDGEPNMB);
			ILFNCMGHOHF.Add(PAPJDGEPNMB, value);
		}
		return value;
	}

	private bool BOJMMIHCNLL(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TNUMBER;
	}

	private bool HJFPPECJDPF(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) != FMPPFHIOMEA.LUA_TSTRING)
		{
			return HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, OGDJMLEPNMA);
		}
		return true;
	}

	private bool OJHPIKCCBML(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) != FMPPFHIOMEA.LUA_TNUMBER)
		{
			return HPOICJENMAH.CGMNELMMJAG(KAMIBMCMPJA, OGDJMLEPNMA);
		}
		return true;
	}

	private bool DOOGJFIFKEN(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) != FMPPFHIOMEA.LUA_TNUMBER)
		{
			return HPOICJENMAH.ADAODKMLDOH(KAMIBMCMPJA, OGDJMLEPNMA);
		}
		return true;
	}

	public void MMBJCFLEMGP(Type PAPJDGEPNMB, FIBLGIKNEMA JFEMBNIKNLP)
	{
		ILFNCMGHOHF.set_Item(PAPJDGEPNMB, JFEMBNIKNLP);
	}

	public FIBLGIKNEMA BJNLNPMMFKI(FIBLGIKNEMA JFEMBNIKNLP)
	{
		JHNJEKLICDC jHNJEKLICDC = new JHNJEKLICDC();
		jHNJEKLICDC.oc = JFEMBNIKNLP;
		return (IntPtr L, int idx) => HPOICJENMAH.KJPICIIOLOE(L, idx) || jHNJEKLICDC.oc(L, idx);
	}

	private bool BCPNJJDCGCA(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TLIGHTUSERDATA;
	}

	private bool HFDAGMDIHJH(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (!HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, OGDJMLEPNMA) && !HPOICJENMAH.LPIJFALJKCK(KAMIBMCMPJA, OGDJMLEPNMA))
		{
			if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				return AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA) is HEMOFEBKPBA;
			}
			return false;
		}
		return true;
	}

	private bool EANNCCPAGBE(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) != FMPPFHIOMEA.LUA_TNUMBER)
		{
			return AMAAGLKOCEL.FNPMCKDJFOE(KAMIBMCMPJA, OGDJMLEPNMA);
		}
		return true;
	}

	private static bool FOOAKGBBMLK(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return true;
	}

	private FIBLGIKNEMA CPNNKOMPOFJ(Type PAPJDGEPNMB)
	{
		NLFJNNNLPAO CS_0024_003C_003E8__locals22 = new NLFJNNNLPAO();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals22.fixTypeCheck = (IntPtr L, int idx) =>
		{
			if (HPOICJENMAH.KFCLOMNCKBK(L, idx) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				object obj = CS_0024_003C_003E8__locals22._003C_003E4__this.AMAAGLKOCEL.AAHLDFILEFH(L, idx);
				if (obj != null)
				{
					return CS_0024_003C_003E8__locals22.type.IsAssignableFrom(obj.GetType());
				}
				Type type = CS_0024_003C_003E8__locals22._003C_003E4__this.AMAAGLKOCEL.PKKHKAKMALM(L, idx);
				if (type != null)
				{
					return CS_0024_003C_003E8__locals22.type.IsAssignableFrom(type);
				}
			}
			return false;
		};
		if (!CS_0024_003C_003E8__locals22.type.GBMNLAHHMMH() && typeof(Delegate).IsAssignableFrom(CS_0024_003C_003E8__locals22.type))
		{
			return (IntPtr L, int idx) => HPOICJENMAH.KJPICIIOLOE(L, idx) || HPOICJENMAH.LPIJFALJKCK(L, idx) || CS_0024_003C_003E8__locals22.fixTypeCheck(L, idx);
		}
		if (IELPCHNHIAE.AAHHAIDKIOP(CS_0024_003C_003E8__locals22.type))
		{
			return CS_0024_003C_003E8__locals22.fixTypeCheck;
		}
		if (CS_0024_003C_003E8__locals22.type.MJGDAOFGMLO())
		{
			return (IntPtr L, int idx) => HPOICJENMAH.KJPICIIOLOE(L, idx) || HPOICJENMAH.ONKCLEDLDDM(L, idx) || CS_0024_003C_003E8__locals22.fixTypeCheck(L, idx);
		}
		if (CS_0024_003C_003E8__locals22.type.MGOPGJFCLBJ() && CS_0024_003C_003E8__locals22.type.GetConstructor(Type.EmptyTypes) != null)
		{
			return (IntPtr L, int idx) => HPOICJENMAH.KJPICIIOLOE(L, idx) || HPOICJENMAH.ONKCLEDLDDM(L, idx) || CS_0024_003C_003E8__locals22.fixTypeCheck(L, idx);
		}
		if (IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals22.type))
		{
			return (IntPtr L, int idx) => HPOICJENMAH.ONKCLEDLDDM(L, idx) || CS_0024_003C_003E8__locals22.fixTypeCheck(L, idx);
		}
		if (CS_0024_003C_003E8__locals22.type.IsArray)
		{
			return (IntPtr L, int idx) => HPOICJENMAH.KJPICIIOLOE(L, idx) || HPOICJENMAH.ONKCLEDLDDM(L, idx) || CS_0024_003C_003E8__locals22.fixTypeCheck(L, idx);
		}
		return (IntPtr L, int idx) => HPOICJENMAH.KJPICIIOLOE(L, idx) || CS_0024_003C_003E8__locals22.fixTypeCheck(L, idx);
	}

	public PPNCNGDNLPK(BOBHLFMFMNG AMAAGLKOCEL)
	{
		this.AMAAGLKOCEL = AMAAGLKOCEL;
		ILFNCMGHOHF.set_Item(typeof(sbyte), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(byte), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(short), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(ushort), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(int), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(uint), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(long), (FIBLGIKNEMA)OJHPIKCCBML);
		ILFNCMGHOHF.set_Item(typeof(ulong), (FIBLGIKNEMA)DOOGJFIFKEN);
		ILFNCMGHOHF.set_Item(typeof(double), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(char), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(float), (FIBLGIKNEMA)BOJMMIHCNLL);
		ILFNCMGHOHF.set_Item(typeof(decimal), (FIBLGIKNEMA)EANNCCPAGBE);
		ILFNCMGHOHF.set_Item(typeof(bool), (FIBLGIKNEMA)HHCMGIBGKPH);
		ILFNCMGHOHF.set_Item(typeof(string), (FIBLGIKNEMA)HJFPPECJDPF);
		ILFNCMGHOHF.set_Item(typeof(object), (FIBLGIKNEMA)FOOAKGBBMLK);
		ILFNCMGHOHF.set_Item(typeof(byte[]), (FIBLGIKNEMA)CPAAJLNNKIH);
		ILFNCMGHOHF.set_Item(typeof(IntPtr), (FIBLGIKNEMA)BCPNJJDCGCA);
		ILFNCMGHOHF.set_Item(typeof(LACJHPEEBJD), (FIBLGIKNEMA)NKOAFPPADBO);
		ILFNCMGHOHF.set_Item(typeof(HEMOFEBKPBA), (FIBLGIKNEMA)HFDAGMDIHJH);
	}
}
