using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

public class HNBEBEBABFI
{
	[CompilerGenerated]
	private sealed class IHMAOGKBLIE
	{
		public HNBEBEBABFI _003C_003E4__this;

		public Type type;

		public LHGMPGGDOEC fixTypeGetter;

		internal object LLLNLLDJGKD(IntPtr L, int idx, object target)
		{
			object obj = fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return null;
			}
			obj = ((target == null) ? Activator.CreateInstance(type) : target);
			int num = HPOICJENMAH.GCMKMKHKMMI(L);
			idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
			if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
			{
				throw new Exception("stack overflow while cast to " + type);
			}
			FieldInfo[] fields = type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				HPOICJENMAH.AMACIIDCECI(L, fieldInfo.Name);
				HPOICJENMAH.MPAGJFKMGCI(L, idx);
				if (!HPOICJENMAH.KJPICIIOLOE(L, -1))
				{
					try
					{
						fieldInfo.SetValue(obj, _003C_003E4__this.KDEODJLNJAL(fieldInfo.FieldType)(L, num + 1, (target == null || fieldInfo.FieldType.FGABPLBMMFK() || fieldInfo.FieldType == typeof(string)) ? null : fieldInfo.GetValue(obj)));
					}
					catch (Exception ex)
					{
						throw new Exception("exception in tran " + fieldInfo.Name + ", msg=" + ex.Message);
					}
				}
				HPOICJENMAH.FAAKKCPBKGO(L, 1);
			}
			return obj;
		}

		internal object LOMPHNHAHFK(IntPtr L, int idx, object target)
		{
			object obj = fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.LPIJFALJKCK(L, idx))
			{
				return null;
			}
			return _003C_003E4__this.AMAAGLKOCEL.LPGJGKLLMMH(L, null, idx);
		}

		internal object MDMLBECENNF(IntPtr L, int idx, object target)
		{
			object obj = fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.LPIJFALJKCK(L, idx))
			{
				return null;
			}
			return _003C_003E4__this.AMAAGLKOCEL.LPGJGKLLMMH(L, type, idx);
		}

		internal object DEJNFDDINGL(IntPtr L, int idx, object target)
		{
			object obj = fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return null;
			}
			return _003C_003E4__this.AMAAGLKOCEL.MLAFDPNMEFH(L, type, idx);
		}

		internal object DIPLILDJBNG(IntPtr L, int idx, object target)
		{
			if (HPOICJENMAH.KFCLOMNCKBK(L, idx) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				object obj = _003C_003E4__this.AMAAGLKOCEL.AAHLDFILEFH(L, idx);
				if (obj == null || !type.IsAssignableFrom(obj.GetType()))
				{
					return null;
				}
				return obj;
			}
			return null;
		}

		internal object HAPNLOHAKLD(IntPtr L, int idx, object target)
		{
			object obj = fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			return HPOICJENMAH.KFCLOMNCKBK(L, idx) switch
			{
				FMPPFHIOMEA.LUA_TSTRING => Enum.Parse(type, HPOICJENMAH.BAHPHLNEHEJ(L, idx)), 
				FMPPFHIOMEA.LUA_TNUMBER => Enum.ToObject(type, HPOICJENMAH.JKOLGKLPIDM(L, idx)), 
				_ => throw new InvalidCastException("invalid value for enum " + type), 
			};
		}

		internal object OALIENNBFHO(IntPtr L, int idx, object target)
		{
			object obj = fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return null;
			}
			uint num = HPOICJENMAH.LEKDJFJMFLJ(L, idx);
			int num2 = HPOICJENMAH.GCMKMKHKMMI(L);
			idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
			Type elementType = type.GetElementType();
			LHGMPGGDOEC lHGMPGGDOEC = _003C_003E4__this.KDEODJLNJAL(elementType);
			Array array = ((target == null) ? Array.CreateInstance(elementType, (int)num) : (target as Array));
			if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
			{
				throw new Exception("stack overflow while cast to Array");
			}
			for (int i = 0; i < num; i++)
			{
				HPOICJENMAH.PDKHMDEMGCI(L, i + 1);
				HPOICJENMAH.MPAGJFKMGCI(L, idx);
				if (elementType.FGABPLBMMFK())
				{
					if (!DPCHNIGGHFE.LCDCDOKMPBA(type, L, array, i, num2 + 1))
					{
						array.SetValue(lHGMPGGDOEC(L, num2 + 1, null), i);
					}
				}
				else if (OFHNDDCDCBL.MMCPKPHAKFE == null || !OFHNDDCDCBL.MMCPKPHAKFE(type, L, _003C_003E4__this.AMAAGLKOCEL, array, i, num2 + 1))
				{
					array.SetValue(lHGMPGGDOEC(L, num2 + 1, null), i);
				}
				HPOICJENMAH.FAAKKCPBKGO(L, 1);
			}
			return array;
		}

		public IHMAOGKBLIE()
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

	[CompilerGenerated]
	private sealed class GFHJOKJPPGL
	{
		public Type elementType;

		public LHGMPGGDOEC elementCaster;

		public IHMAOGKBLIE CS_0024_003C_003E8__locals1;

		internal object AHOHLPNFJAC(IntPtr L, int idx, object target)
		{
			object obj = CS_0024_003C_003E8__locals1.fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return null;
			}
			obj = ((target == null) ? Activator.CreateInstance(CS_0024_003C_003E8__locals1.type) : target);
			int num = HPOICJENMAH.GCMKMKHKMMI(L);
			idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
			IList list = obj as IList;
			uint num2 = HPOICJENMAH.LEKDJFJMFLJ(L, idx);
			if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
			{
				throw new Exception("stack overflow while cast to IList");
			}
			for (int i = 0; i < num2; i++)
			{
				HPOICJENMAH.PDKHMDEMGCI(L, i + 1);
				HPOICJENMAH.MPAGJFKMGCI(L, idx);
				if (i < list.Count && target != null)
				{
					if (CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 1, elementType))
					{
						list.set_Item(i, elementCaster(L, num + 1, list.get_Item(i)));
					}
				}
				else if (CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 1, elementType))
				{
					list.Add(elementCaster(L, num + 1, null));
				}
				HPOICJENMAH.FAAKKCPBKGO(L, 1);
			}
			return obj;
		}

		public GFHJOKJPPGL()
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

	[CompilerGenerated]
	private sealed class NNKBCNAICIL
	{
		public Type keyType;

		public Type valueType;

		public LHGMPGGDOEC keyCaster;

		public LHGMPGGDOEC valueCaster;

		public IHMAOGKBLIE CS_0024_003C_003E8__locals2;

		internal object GPLEBJPEOAJ(IntPtr L, int idx, object target)
		{
			object obj = CS_0024_003C_003E8__locals2.fixTypeGetter(L, idx, target);
			if (obj != null)
			{
				return obj;
			}
			if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
			{
				return null;
			}
			IDictionary dictionary = ((target == null) ? Activator.CreateInstance(CS_0024_003C_003E8__locals2.type) : target) as IDictionary;
			int num = HPOICJENMAH.GCMKMKHKMMI(L);
			idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
			HPOICJENMAH.NNHPLOJOBFK(L);
			if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
			{
				throw new Exception("stack overflow while cast to IDictionary");
			}
			while (HPOICJENMAH.OAKNKGFOKJA(L, idx) != 0)
			{
				if (CS_0024_003C_003E8__locals2._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 1, keyType) && CS_0024_003C_003E8__locals2._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 2, valueType))
				{
					object key = keyCaster(L, num + 1, null);
					dictionary.set_Item(key, valueCaster(L, num + 2, (!dictionary.Contains(key)) ? null : dictionary.get_Item(key)));
				}
				HPOICJENMAH.FAAKKCPBKGO(L, 1);
			}
			return dictionary;
		}

		public NNKBCNAICIL()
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

	[CompilerGenerated]
	private sealed class DIMEOEIDPKI
	{
		public LHGMPGGDOEC oc;

		internal object PCCAIJBCHEA(IntPtr L, int idx, object target)
		{
			if (HPOICJENMAH.KJPICIIOLOE(L, idx))
			{
				return null;
			}
			return oc(L, idx, target);
		}

		public DIMEOEIDPKI()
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

	private Dictionary<Type, LHGMPGGDOEC> PNBGMPMJNDK = new Dictionary<Type, LHGMPGGDOEC>();

	private BOBHLFMFMNG AMAAGLKOCEL;

	private static object HKHCKCGHEDM(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return (ushort)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object FEIAALGAMDG(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return (float)HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object OBIPHKDHIPP(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return (short)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object DCGPEJIODMP(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return (sbyte)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private LHGMPGGDOEC GBONGNFBAFH(LHGMPGGDOEC JFEMBNIKNLP)
	{
		DIMEOEIDPKI dIMEOEIDPKI = new DIMEOEIDPKI();
		dIMEOEIDPKI.oc = JFEMBNIKNLP;
		return (IntPtr L, int idx, object target) => HPOICJENMAH.KJPICIIOLOE(L, idx) ? null : dIMEOEIDPKI.oc(L, idx, target);
	}

	private object BHOICHHHLNP(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.IHNONBHJFHN(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object NGHIIAPOANO(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.CCBJHMKPEPG(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object PDMBDBIJMAF(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.DADJPMHAEIN(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object BOECPIDLPEM(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private object EBCBIJIDLNE(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		switch (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA))
		{
		case FMPPFHIOMEA.LUA_TNUMBER:
			if (HPOICJENMAH.CGMNELMMJAG(KAMIBMCMPJA, OGDJMLEPNMA))
			{
				return HPOICJENMAH.CCBJHMKPEPG(KAMIBMCMPJA, OGDJMLEPNMA);
			}
			if (HPOICJENMAH.HBCBLHFLKHL(KAMIBMCMPJA, OGDJMLEPNMA))
			{
				return HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
			}
			return HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, OGDJMLEPNMA);
		case FMPPFHIOMEA.LUA_TSTRING:
			return HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, OGDJMLEPNMA);
		case FMPPFHIOMEA.LUA_TBOOLEAN:
			return HPOICJENMAH.OJCLDAMBFNB(KAMIBMCMPJA, OGDJMLEPNMA);
		case FMPPFHIOMEA.LUA_TTABLE:
			return PAENLMDHBMJ(KAMIBMCMPJA, OGDJMLEPNMA, null);
		case FMPPFHIOMEA.LUA_TFUNCTION:
			return FHGCOGKOOIN(KAMIBMCMPJA, OGDJMLEPNMA, null);
		case FMPPFHIOMEA.LUA_TUSERDATA:
		{
			if (HPOICJENMAH.CGMNELMMJAG(KAMIBMCMPJA, OGDJMLEPNMA))
			{
				return HPOICJENMAH.CCBJHMKPEPG(KAMIBMCMPJA, OGDJMLEPNMA);
			}
			if (HPOICJENMAH.ADAODKMLDOH(KAMIBMCMPJA, OGDJMLEPNMA))
			{
				return HPOICJENMAH.PPIKBPIBFJN(KAMIBMCMPJA, OGDJMLEPNMA);
			}
			object obj = AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA);
			if (!(obj is BFBILPANIGJ))
			{
				return obj;
			}
			return (obj as BFBILPANIGJ).KKGEHCPMFDC;
		}
		default:
			return null;
		}
	}

	private static object GLALPLILLDM(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.OJCLDAMBFNB(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private LHGMPGGDOEC LHDFLPKBEPM(Type PAPJDGEPNMB)
	{
		IHMAOGKBLIE CS_0024_003C_003E8__locals76 = new IHMAOGKBLIE();
		CS_0024_003C_003E8__locals76._003C_003E4__this = this;
		CS_0024_003C_003E8__locals76.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals76.fixTypeGetter = (IntPtr L, int idx, object target) =>
		{
			if (HPOICJENMAH.KFCLOMNCKBK(L, idx) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				object obj = CS_0024_003C_003E8__locals76._003C_003E4__this.AMAAGLKOCEL.AAHLDFILEFH(L, idx);
				if (obj == null || !CS_0024_003C_003E8__locals76.type.IsAssignableFrom(obj.GetType()))
				{
					return (object)null;
				}
				return obj;
			}
			return (object)null;
		};
		if (typeof(Delegate).IsAssignableFrom(CS_0024_003C_003E8__locals76.type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals76.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				return (!HPOICJENMAH.LPIJFALJKCK(L, idx)) ? null : CS_0024_003C_003E8__locals76._003C_003E4__this.AMAAGLKOCEL.LPGJGKLLMMH(L, CS_0024_003C_003E8__locals76.type, idx);
			};
		}
		if (typeof(ANJMFHIAKAJ).IsAssignableFrom(CS_0024_003C_003E8__locals76.type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals76.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				return (!HPOICJENMAH.LPIJFALJKCK(L, idx)) ? null : CS_0024_003C_003E8__locals76._003C_003E4__this.AMAAGLKOCEL.LPGJGKLLMMH(L, null, idx);
			};
		}
		if (CS_0024_003C_003E8__locals76.type.MJGDAOFGMLO())
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals76.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				return (!HPOICJENMAH.ONKCLEDLDDM(L, idx)) ? null : CS_0024_003C_003E8__locals76._003C_003E4__this.AMAAGLKOCEL.MLAFDPNMEFH(L, CS_0024_003C_003E8__locals76.type, idx);
			};
		}
		if (IELPCHNHIAE.AAHHAIDKIOP(CS_0024_003C_003E8__locals76.type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals76.fixTypeGetter(L, idx, target);
				return (obj != null) ? obj : (HPOICJENMAH.KFCLOMNCKBK(L, idx) switch
				{
					FMPPFHIOMEA.LUA_TSTRING => Enum.Parse(CS_0024_003C_003E8__locals76.type, HPOICJENMAH.BAHPHLNEHEJ(L, idx)), 
					FMPPFHIOMEA.LUA_TNUMBER => Enum.ToObject(CS_0024_003C_003E8__locals76.type, HPOICJENMAH.JKOLGKLPIDM(L, idx)), 
					_ => throw new InvalidCastException("invalid value for enum " + CS_0024_003C_003E8__locals76.type), 
				});
			};
		}
		if (CS_0024_003C_003E8__locals76.type.IsArray)
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals76.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
				{
					return (object)null;
				}
				uint num = HPOICJENMAH.LEKDJFJMFLJ(L, idx);
				int num2 = HPOICJENMAH.GCMKMKHKMMI(L);
				idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
				Type elementType = CS_0024_003C_003E8__locals76.type.GetElementType();
				LHGMPGGDOEC lHGMPGGDOEC = CS_0024_003C_003E8__locals76._003C_003E4__this.KDEODJLNJAL(elementType);
				Array array = ((target == null) ? Array.CreateInstance(elementType, (int)num) : (target as Array));
				if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
				{
					throw new Exception("stack overflow while cast to Array");
				}
				for (int i = 0; i < num; i++)
				{
					HPOICJENMAH.PDKHMDEMGCI(L, i + 1);
					HPOICJENMAH.MPAGJFKMGCI(L, idx);
					if (elementType.FGABPLBMMFK())
					{
						if (!DPCHNIGGHFE.LCDCDOKMPBA(CS_0024_003C_003E8__locals76.type, L, array, i, num2 + 1))
						{
							array.SetValue(lHGMPGGDOEC(L, num2 + 1, null), i);
						}
					}
					else if (OFHNDDCDCBL.MMCPKPHAKFE == null || !OFHNDDCDCBL.MMCPKPHAKFE(CS_0024_003C_003E8__locals76.type, L, CS_0024_003C_003E8__locals76._003C_003E4__this.AMAAGLKOCEL, array, i, num2 + 1))
					{
						array.SetValue(lHGMPGGDOEC(L, num2 + 1, null), i);
					}
					HPOICJENMAH.FAAKKCPBKGO(L, 1);
				}
				return array;
			};
		}
		if (typeof(IList).IsAssignableFrom(CS_0024_003C_003E8__locals76.type) && CS_0024_003C_003E8__locals76.type.CADDFNLGIKB())
		{
			GFHJOKJPPGL CS_0024_003C_003E8__locals63 = new GFHJOKJPPGL();
			CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals76;
			CS_0024_003C_003E8__locals63.elementType = CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals1.type.GetGenericArguments()[0];
			CS_0024_003C_003E8__locals63.elementCaster = KDEODJLNJAL(CS_0024_003C_003E8__locals63.elementType);
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals1.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
				{
					return (object)null;
				}
				obj = ((target == null) ? Activator.CreateInstance(CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals1.type) : target);
				int num = HPOICJENMAH.GCMKMKHKMMI(L);
				idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
				IList list = obj as IList;
				uint num2 = HPOICJENMAH.LEKDJFJMFLJ(L, idx);
				if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
				{
					throw new Exception("stack overflow while cast to IList");
				}
				for (int i = 0; i < num2; i++)
				{
					HPOICJENMAH.PDKHMDEMGCI(L, i + 1);
					HPOICJENMAH.MPAGJFKMGCI(L, idx);
					if (i < list.Count && target != null)
					{
						if (CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 1, CS_0024_003C_003E8__locals63.elementType))
						{
							list.set_Item(i, CS_0024_003C_003E8__locals63.elementCaster(L, num + 1, list.get_Item(i)));
						}
					}
					else if (CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 1, CS_0024_003C_003E8__locals63.elementType))
					{
						list.Add(CS_0024_003C_003E8__locals63.elementCaster(L, num + 1, null));
					}
					HPOICJENMAH.FAAKKCPBKGO(L, 1);
				}
				return obj;
			};
		}
		if (typeof(IDictionary).IsAssignableFrom(CS_0024_003C_003E8__locals76.type) && CS_0024_003C_003E8__locals76.type.CADDFNLGIKB())
		{
			NNKBCNAICIL CS_0024_003C_003E8__locals71 = new NNKBCNAICIL();
			CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals76;
			CS_0024_003C_003E8__locals71.keyType = CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2.type.GetGenericArguments()[0];
			CS_0024_003C_003E8__locals71.keyCaster = KDEODJLNJAL(CS_0024_003C_003E8__locals71.keyType);
			CS_0024_003C_003E8__locals71.valueType = CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2.type.GetGenericArguments()[1];
			CS_0024_003C_003E8__locals71.valueCaster = KDEODJLNJAL(CS_0024_003C_003E8__locals71.valueType);
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
				{
					return (object)null;
				}
				IDictionary dictionary = ((target == null) ? Activator.CreateInstance(CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2.type) : target) as IDictionary;
				int num = HPOICJENMAH.GCMKMKHKMMI(L);
				idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
				HPOICJENMAH.NNHPLOJOBFK(L);
				if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
				{
					throw new Exception("stack overflow while cast to IDictionary");
				}
				while (HPOICJENMAH.OAKNKGFOKJA(L, idx) != 0)
				{
					if (CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 1, CS_0024_003C_003E8__locals71.keyType) && CS_0024_003C_003E8__locals71.CS_0024_003C_003E8__locals2._003C_003E4__this.AMAAGLKOCEL.OAAOPNIDFAH(L, num + 2, CS_0024_003C_003E8__locals71.valueType))
					{
						object key = CS_0024_003C_003E8__locals71.keyCaster(L, num + 1, null);
						dictionary.set_Item(key, CS_0024_003C_003E8__locals71.valueCaster(L, num + 2, (!dictionary.Contains(key)) ? null : dictionary.get_Item(key)));
					}
					HPOICJENMAH.FAAKKCPBKGO(L, 1);
				}
				return dictionary;
			};
		}
		if ((CS_0024_003C_003E8__locals76.type.MGOPGJFCLBJ() && CS_0024_003C_003E8__locals76.type.GetConstructor(Type.EmptyTypes) != null) || (IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals76.type) && !IELPCHNHIAE.AAHHAIDKIOP(CS_0024_003C_003E8__locals76.type)))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = CS_0024_003C_003E8__locals76.fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!HPOICJENMAH.ONKCLEDLDDM(L, idx))
				{
					return (object)null;
				}
				obj = ((target == null) ? Activator.CreateInstance(CS_0024_003C_003E8__locals76.type) : target);
				int num = HPOICJENMAH.GCMKMKHKMMI(L);
				idx = ((idx > 0) ? idx : (HPOICJENMAH.GCMKMKHKMMI(L) + idx + 1));
				if (!HPOICJENMAH.FPJDDKDMIBM(L, 1))
				{
					throw new Exception("stack overflow while cast to " + CS_0024_003C_003E8__locals76.type);
				}
				FieldInfo[] fields = CS_0024_003C_003E8__locals76.type.GetFields();
				foreach (FieldInfo fieldInfo in fields)
				{
					HPOICJENMAH.AMACIIDCECI(L, fieldInfo.Name);
					HPOICJENMAH.MPAGJFKMGCI(L, idx);
					if (!HPOICJENMAH.KJPICIIOLOE(L, -1))
					{
						try
						{
							fieldInfo.SetValue(obj, CS_0024_003C_003E8__locals76._003C_003E4__this.KDEODJLNJAL(fieldInfo.FieldType)(L, num + 1, (target == null || fieldInfo.FieldType.FGABPLBMMFK() || fieldInfo.FieldType == typeof(string)) ? null : fieldInfo.GetValue(obj)));
						}
						catch (Exception ex)
						{
							throw new Exception("exception in tran " + fieldInfo.Name + ", msg=" + ex.Message);
						}
					}
					HPOICJENMAH.FAAKKCPBKGO(L, 1);
				}
				return obj;
			};
		}
		return CS_0024_003C_003E8__locals76.fixTypeGetter;
	}

	private static object DPLLJJDKNKH(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public LHGMPGGDOEC KDEODJLNJAL(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB.IsByRef)
		{
			PAPJDGEPNMB = PAPJDGEPNMB.GetElementType();
		}
		Type underlyingType = Nullable.GetUnderlyingType(PAPJDGEPNMB);
		if (underlyingType != null)
		{
			return GBONGNFBAFH(KDEODJLNJAL(underlyingType));
		}
		if (!PNBGMPMJNDK.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value = LHDFLPKBEPM(PAPJDGEPNMB);
			PNBGMPMJNDK.Add(PAPJDGEPNMB, value);
		}
		return value;
	}

	private object FBPHIEFHIJE(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		AMAAGLKOCEL.GMBACJEEACH(KAMIBMCMPJA, OGDJMLEPNMA, out var AANCOLACKNB);
		return AANCOLACKNB;
	}

	private object PGEOGDMMLPA(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TSTRING)
		{
			return HPOICJENMAH.GANBDDBLCCP(KAMIBMCMPJA, OGDJMLEPNMA);
		}
		object obj = AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA);
		if (!(obj is BFBILPANIGJ))
		{
			return obj as byte[];
		}
		return (obj as BFBILPANIGJ).KKGEHCPMFDC;
	}

	private object PAENLMDHBMJ(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TUSERDATA)
		{
			object obj = AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA);
			if (obj == null || !(obj is LACJHPEEBJD))
			{
				return null;
			}
			return obj;
		}
		if (!HPOICJENMAH.ONKCLEDLDDM(KAMIBMCMPJA, OGDJMLEPNMA))
		{
			return null;
		}
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
		return new LACJHPEEBJD(HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA), AMAAGLKOCEL.KHMOHFCNBGB);
	}

	private static object DFMEHLGEFJI(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.PPIKBPIBFJN(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private object FHGCOGKOOIN(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TUSERDATA)
		{
			object obj = AMAAGLKOCEL.AAHLDFILEFH(KAMIBMCMPJA, OGDJMLEPNMA);
			if (obj == null || !(obj is HEMOFEBKPBA))
			{
				return null;
			}
			return obj;
		}
		if (!HPOICJENMAH.LPIJFALJKCK(KAMIBMCMPJA, OGDJMLEPNMA))
		{
			return null;
		}
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
		return new HEMOFEBKPBA(HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA), AMAAGLKOCEL.KHMOHFCNBGB);
	}

	private static object AOFOCBBDLKM(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public void BDHEBBMNNIN(Type PAPJDGEPNMB, LHGMPGGDOEC JFEMBNIKNLP)
	{
		PNBGMPMJNDK.set_Item(PAPJDGEPNMB, JFEMBNIKNLP);
	}

	public HNBEBEBABFI(BOBHLFMFMNG AMAAGLKOCEL)
	{
		this.AMAAGLKOCEL = AMAAGLKOCEL;
		PNBGMPMJNDK.set_Item(typeof(char), (LHGMPGGDOEC)LFMBLLBCEFO);
		PNBGMPMJNDK.set_Item(typeof(sbyte), (LHGMPGGDOEC)DCGPEJIODMP);
		PNBGMPMJNDK.set_Item(typeof(byte), (LHGMPGGDOEC)BCOEAKLFFNI);
		PNBGMPMJNDK.set_Item(typeof(short), (LHGMPGGDOEC)OBIPHKDHIPP);
		PNBGMPMJNDK.set_Item(typeof(ushort), (LHGMPGGDOEC)HKHCKCGHEDM);
		PNBGMPMJNDK.set_Item(typeof(int), (LHGMPGGDOEC)DPLLJJDKNKH);
		PNBGMPMJNDK.set_Item(typeof(uint), (LHGMPGGDOEC)PDMBDBIJMAF);
		PNBGMPMJNDK.set_Item(typeof(long), (LHGMPGGDOEC)NGHIIAPOANO);
		PNBGMPMJNDK.set_Item(typeof(ulong), (LHGMPGGDOEC)DFMEHLGEFJI);
		PNBGMPMJNDK.set_Item(typeof(double), (LHGMPGGDOEC)AOFOCBBDLKM);
		PNBGMPMJNDK.set_Item(typeof(float), (LHGMPGGDOEC)FEIAALGAMDG);
		PNBGMPMJNDK.set_Item(typeof(decimal), (LHGMPGGDOEC)FBPHIEFHIJE);
		PNBGMPMJNDK.set_Item(typeof(bool), (LHGMPGGDOEC)GLALPLILLDM);
		PNBGMPMJNDK.set_Item(typeof(string), (LHGMPGGDOEC)BOECPIDLPEM);
		PNBGMPMJNDK.set_Item(typeof(object), (LHGMPGGDOEC)EBCBIJIDLNE);
		PNBGMPMJNDK.set_Item(typeof(byte[]), (LHGMPGGDOEC)PGEOGDMMLPA);
		PNBGMPMJNDK.set_Item(typeof(IntPtr), (LHGMPGGDOEC)BHOICHHHLNP);
		PNBGMPMJNDK.set_Item(typeof(LACJHPEEBJD), (LHGMPGGDOEC)PAENLMDHBMJ);
		PNBGMPMJNDK.set_Item(typeof(HEMOFEBKPBA), (LHGMPGGDOEC)FHGCOGKOOIN);
	}

	private static object BCOEAKLFFNI(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return (byte)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static object LFMBLLBCEFO(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object IEELGIJIDAL)
	{
		return (char)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, OGDJMLEPNMA);
	}
}
