using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using StringToLambda;

[AKKEFECJKHH]
public class MILLDNHJCKM
{
	[CompilerGenerated]
	private sealed class HCACDIKCMCF
	{
		public NMACNIOGHKJ token;

		internal bool LJCHMNDIBDJ(ParameterExpression p)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal bool EKFNKJBIEKF(ParameterExpression p)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		public HCACDIKCMCF()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	[CompilerGenerated]
	private sealed class CDKOJFNPJIH
	{
		public Type[] paramTypes;

		public CDKOJFNPJIH()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal bool ONEIPGADKFH(_003C_003Ef__AnonymousType0<Type[], ConstructorInfo> p)
		{
			return p.Parameters.Length == paramTypes.Length;
		}

		internal unsafe bool CLFMKONGBPD(_003C_003Ef__AnonymousType0<Type[], ConstructorInfo> p)
		{
			return ((IEnumerable<Type>)p.Parameters).Select((Func<Type, Type>)((Type r) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})).SequenceEqual(((IEnumerable<Type>)paramTypes).Select((Func<Type, Type>)((Type r) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})), new global::INCNMJKHMNB<Type>((Type x, Type y) => x.IsAssignableFrom(y) || y.IsAssignableFrom(x) || x == y));
		}
	}

	[CompilerGenerated]
	private sealed class NOLMNDCLGJE : IEnumerable<MemberBinding>, IEnumerable, IEnumerator<MemberBinding>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private MemberBinding _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Type type;

		public Type _003C_003E3__type;

		public MILLDNHJCKM _003C_003E4__this;

		MemberBinding IEnumerator<MemberBinding>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public NOLMNDCLGJE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			MILLDNHJCKM mILLDNHJCKM = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_007e;
			}
			_003C_003E1__state = -1;
			NMACNIOGHKJ nMACNIOGHKJ = NMACNIOGHKJ.KCACOICILOO;
			goto IL_008a;
			IL_007e:
			nMACNIOGHKJ = mILLDNHJCKM.HOGCADMMPNL.MCHDLFOLIFB();
			goto IL_008a;
			IL_008a:
			if (nMACNIOGHKJ.GPNEDNDNELJ != HJAGEPFGBJC.CloseBrace)
			{
				NMACNIOGHKJ nMACNIOGHKJ2 = (nMACNIOGHKJ = mILLDNHJCKM.HOGCADMMPNL.MCHDLFOLIFB());
				if (nMACNIOGHKJ2.GPNEDNDNELJ != HJAGEPFGBJC.CloseBrace)
				{
					PropertyInfo property = type.GetProperty(nMACNIOGHKJ.ODABMLGKIBL);
					mILLDNHJCKM.HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.Equal, LMCIONGHGMK: true);
					AJBBIHPNKBA aJBBIHPNKBA = mILLDNHJCKM.DHHKBIHHKBA();
					if (aJBBIHPNKBA.EOKMEBKMKNC != null)
					{
						_003C_003E2__current = mILLDNHJCKM.EFAJNAJIBMI(property, aJBBIHPNKBA.EOKMEBKMKNC);
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_007e;
				}
			}
			return false;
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

		[DebuggerHidden]
		IEnumerator<MemberBinding> IEnumerable<MemberBinding>.GetEnumerator()
		{
			NOLMNDCLGJE nOLMNDCLGJE;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				nOLMNDCLGJE = this;
			}
			else
			{
				nOLMNDCLGJE = new NOLMNDCLGJE(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			nOLMNDCLGJE.type = _003C_003E3__type;
			return nOLMNDCLGJE;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<MemberBinding>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class JIIPMABOIEK : IEnumerable<Expression>, IEnumerable, IEnumerator<Expression>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Expression _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool isReadPrefix;

		public bool _003C_003E3__isReadPrefix;

		public MILLDNHJCKM _003C_003E4__this;

		private AJBBIHPNKBA _003Cresult_003E5__2;

		Expression IEnumerator<Expression>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ << (int)/*Error near IL_0003: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ << (int)/*Error near IL_0003: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JIIPMABOIEK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			MILLDNHJCKM mILLDNHJCKM = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00b5;
			}
			_003C_003E1__state = -1;
			if (!isReadPrefix)
			{
				NMACNIOGHKJ nMACNIOGHKJ = mILLDNHJCKM.HOGCADMMPNL.HNBLIDDFDFM();
				if (nMACNIOGHKJ.GPNEDNDNELJ == HJAGEPFGBJC.OpenBrace || nMACNIOGHKJ.GPNEDNDNELJ == HJAGEPFGBJC.OpenBracket || nMACNIOGHKJ.GPNEDNDNELJ == HJAGEPFGBJC.OpenParen)
				{
					mILLDNHJCKM.HOGCADMMPNL.MCHDLFOLIFB();
				}
			}
			_003Cresult_003E5__2 = AJBBIHPNKBA.KCACOICILOO;
			goto IL_006e;
			IL_00b5:
			if (_003Cresult_003E5__2.EFPFDKIPDNN)
			{
				return false;
			}
			goto IL_006e;
			IL_006e:
			_ = mILLDNHJCKM.HOGCADMMPNL.Index;
			_003Cresult_003E5__2 = mILLDNHJCKM.DHHKBIHHKBA();
			if (_003Cresult_003E5__2.EOKMEBKMKNC != null)
			{
				_003C_003E2__current = _003Cresult_003E5__2.EOKMEBKMKNC;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_00b5;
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

		[DebuggerHidden]
		IEnumerator<Expression> IEnumerable<Expression>.GetEnumerator()
		{
			JIIPMABOIEK jIIPMABOIEK;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				jIIPMABOIEK = this;
			}
			else
			{
				jIIPMABOIEK = new JIIPMABOIEK(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			jIIPMABOIEK.isReadPrefix = _003C_003E3__isReadPrefix;
			return jIIPMABOIEK;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Expression>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class KAMHMIEGODC
	{
		public string name;

		public Type[] genericParameterTypes;

		public Type[] paramTypes;

		public Type[] genericParamTypes;

		public List<ParameterInfo> genericTypes;

		internal bool BEOMOIOLOAM(_003C_003Ef__AnonymousType2<ParameterInfo[], MethodInfo, string> p)
		{
			for (int i = 0; i < paramTypes.Length; i++)
			{
				Type parameterType = p.Prameters[i].ParameterType;
				if (parameterType.FullName != null)
				{
					Type type = paramTypes[i];
					if (!(parameterType == type))
					{
						return false;
					}
				}
			}
			return true;
		}

		internal Type OMKHFOGLMAB(char x, int y)
		{
			if (x != '1')
			{
				return null;
			}
			return paramTypes[y];
		}

		internal bool FBILLMAOMPI(MethodInfo p)
		{
			if (p.IsGenericMethod)
			{
				return p.GetGenericArguments().Length == genericParameterTypes.Length;
			}
			return false;
		}

		internal bool GOFANDHPEEF(MethodInfo p)
		{
			if (p.IsGenericMethod)
			{
				return p.GetParameters().Length == paramTypes.Length;
			}
			return false;
		}

		internal MethodInfo GJNEEIKDHDM(MethodInfo p)
		{
			return p.MakeGenericMethod(genericParameterTypes);
		}

		public KAMHMIEGODC()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal bool JHHJOHPMPOP(MethodInfo p)
		{
			return (from r in p.GetParameters()
				select r.ParameterType).SequenceEqual(paramTypes);
		}

		internal bool LDAFLEPPPMI(MethodInfo p)
		{
			return p.Name == name;
		}

		internal bool JPJMJILEGLG(MethodInfo p)
		{
			if (p.IsGenericMethod)
			{
				return p.GetGenericArguments().Length != genericParameterTypes.Length;
			}
			return true;
		}

		internal Type NGNMMJCLOAK(Type r)
		{
			MFGAOFANGKP CS_0024_003C_003E8__locals2 = new MFGAOFANGKP();
			CS_0024_003C_003E8__locals2.r = r;
			return genericParamTypes[genericTypes.FindIndex((ParameterInfo p) => p.ParameterType.Name == CS_0024_003C_003E8__locals2.r.Name)];
		}
	}

	[CompilerGenerated]
	private sealed class MFGAOFANGKP
	{
		public Type r;

		internal bool HIACGKDOHMK(ParameterInfo p)
		{
			return p.ParameterType.Name == r.Name;
		}

		public MFGAOFANGKP()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	private static readonly Dictionary<Type, int> LFONHGNPJFP;

	private SymbolParseResult HOGCADMMPNL;

	private LMLHAEDHAJJ PGHPAJCEDGA;

	private Type[] NMGGODBFLDB;

	private Type IEMGFHKLDOL;

	private List<ParameterExpression> CMIICDBGBAD = new List<ParameterExpression>();

	private static readonly string LEBAGAIDOKJ;

	private MethodInfo JANHAAGBLDJ(Type PAPJDGEPNMB, string LOFOELMBDBM, IEnumerable<Expression> JPIJNGIIFJG, bool OOPHMKOMPIL, Type[] MHMMGIGBCFE)
	{
		KAMHMIEGODC CS_0024_003C_003E8__locals20 = new KAMHMIEGODC();
		CS_0024_003C_003E8__locals20.name = LOFOELMBDBM;
		CS_0024_003C_003E8__locals20.genericParameterTypes = MHMMGIGBCFE;
		BindingFlags bindingAttr = ((!OOPHMKOMPIL) ? (BindingFlags.Instance | BindingFlags.Public) : (BindingFlags.Static | BindingFlags.Public));
		MethodInfo[] array = (from p in PAPJDGEPNMB.GetMethods(bindingAttr)
			where p.Name == CS_0024_003C_003E8__locals20.name
			select p).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (CS_0024_003C_003E8__locals20.genericParameterTypes != null && CS_0024_003C_003E8__locals20.genericParameterTypes.Any())
		{
			array = (from p in array
				where p.IsGenericMethod && p.GetGenericArguments().Length == CS_0024_003C_003E8__locals20.genericParameterTypes.Length
				select p.MakeGenericMethod(CS_0024_003C_003E8__locals20.genericParameterTypes)).Concat(array.Where((MethodInfo p) => !p.IsGenericMethod || p.GetGenericArguments().Length != CS_0024_003C_003E8__locals20.genericParameterTypes.Length)).ToArray();
		}
		CS_0024_003C_003E8__locals20.paramTypes = ((JPIJNGIIFJG == null) ? Type.EmptyTypes : JPIJNGIIFJG.Select((Func<Expression, Type>)((Expression p) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ < (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ToArray());
		MethodInfo methodInfo = array.FirstOrDefault((MethodInfo p) => (from r in p.GetParameters()
			select r.ParameterType).SequenceEqual(CS_0024_003C_003E8__locals20.paramTypes));
		if (methodInfo != null)
		{
			return methodInfo;
		}
		var array2 = (from p in array.Where((MethodInfo p) => p.IsGenericMethod && p.GetParameters().Length == CS_0024_003C_003E8__locals20.paramTypes.Length).Select((MethodInfo p, int i) => new
			{
				Prameters = p.GetParameters(),
				Method = p,
				Order = string.Join(string.Empty, from r in p.GetParameters()
					select (r.ParameterType.FullName != null) ? "0" : "1")
			}).Where(p =>
			{
				for (int i = 0; i < CS_0024_003C_003E8__locals20.paramTypes.Length; i++)
				{
					Type parameterType = p.Prameters[i].ParameterType;
					if (parameterType.FullName != null)
					{
						Type type = CS_0024_003C_003E8__locals20.paramTypes[i];
						if (!(parameterType == type))
						{
							return false;
						}
					}
				}
				return true;
			})
			orderby p.Order
			select p).ToArray();
		if (array2.Length == 0)
		{
			return null;
		}
		var anon = array2.First();
		CS_0024_003C_003E8__locals20.genericParamTypes = (from p in anon.Order.Select((char x, int y) => (x != '1') ? null : CS_0024_003C_003E8__locals20.paramTypes[y])
			where p != null
			select p).ToArray();
		CS_0024_003C_003E8__locals20.genericTypes = anon.Prameters.Where((ParameterInfo p) => p.ParameterType.FullName == null).ToList();
		Type[] typeArguments = anon.Method.GetGenericArguments().Select((Type r) =>
		{
			MFGAOFANGKP CS_0024_003C_003E8__locals21 = new MFGAOFANGKP();
			CS_0024_003C_003E8__locals21.r = r;
			return CS_0024_003C_003E8__locals20.genericParamTypes[CS_0024_003C_003E8__locals20.genericTypes.FindIndex((ParameterInfo p) => p.ParameterType.Name == CS_0024_003C_003E8__locals21.r.Name)];
		}).ToArray();
		return anon.Method.MakeGenericMethod(typeArguments);
	}

	public Expression EECINPLEELP(List<ParameterExpression> CLLDLIIOOMJ)
	{
		CMIICDBGBAD = CLLDLIIOOMJ;
		return DHHKBIHHKBA().EOKMEBKMKNC;
	}

	[CompilerGenerated]
	private void GHAOEBOBCNH(KALLHLOCMJH PDHMIFOADMN, int LMOJOLOLOCJ)
	{
		if (PDHMIFOADMN.GHFMPLPDNOL)
		{
			CMIICDBGBAD.Add(Expression.Parameter(PGHPAJCEDGA.EHDNNEELLOF(NMACNIOGHKJ.MEKONCAOKFG(PDHMIFOADMN.NLCEOGLCJCH)), NMACNIOGHKJ.MEKONCAOKFG(PDHMIFOADMN.GCHCBHBKPML)));
		}
		else
		{
			CMIICDBGBAD.Add(Expression.Parameter(NMGGODBFLDB[LMOJOLOLOCJ], NMACNIOGHKJ.MEKONCAOKFG(PDHMIFOADMN.GCHCBHBKPML)));
		}
	}

	static MILLDNHJCKM()
	{
		LFONHGNPJFP = null;
		LEBAGAIDOKJ = typeof(IEnumerable<>).FullName;
		LFONHGNPJFP = new Dictionary<Type, int>();
		LFONHGNPJFP.Add(typeof(byte), 1);
		LFONHGNPJFP.Add(typeof(byte?), 1);
		LFONHGNPJFP.Add(typeof(short), 2);
		LFONHGNPJFP.Add(typeof(short?), 2);
		LFONHGNPJFP.Add(typeof(ushort), 3);
		LFONHGNPJFP.Add(typeof(ushort?), 3);
		LFONHGNPJFP.Add(typeof(int), 4);
		LFONHGNPJFP.Add(typeof(int?), 4);
		LFONHGNPJFP.Add(typeof(uint), 5);
		LFONHGNPJFP.Add(typeof(uint?), 5);
		LFONHGNPJFP.Add(typeof(long), 6);
		LFONHGNPJFP.Add(typeof(long?), 6);
		LFONHGNPJFP.Add(typeof(ulong), 7);
		LFONHGNPJFP.Add(typeof(ulong?), 7);
		LFONHGNPJFP.Add(typeof(float), 8);
		LFONHGNPJFP.Add(typeof(float?), 8);
		LFONHGNPJFP.Add(typeof(double), 9);
		LFONHGNPJFP.Add(typeof(double?), 9);
		LFONHGNPJFP.Add(typeof(decimal), 10);
		LFONHGNPJFP.Add(typeof(decimal?), 10);
	}

	private Type[] PKNGBLGCNKC()
	{
		List<Type> list = new List<Type>();
		if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.LessThan))
		{
			HOGCADMMPNL.MCHDLFOLIFB();
		}
		do
		{
			Type type = PGHPAJCEDGA.FNFLHOLFOJF(null, NLJOILIJPOH: true);
			if (null == type)
			{
				return Array.Empty<Type>();
			}
			list.Add(type);
			if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.Comma))
			{
				HOGCADMMPNL.MCHDLFOLIFB();
			}
		}
		while (!HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.GreaterThan));
		HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.GreaterThan, LMCIONGHGMK: true);
		return list.ToArray();
	}

	public MILLDNHJCKM(SymbolParseResult HOGCADMMPNL, Type FIOLJEINFDA, IEnumerable<string> KIAOPHKEFLG = null, IEnumerable<Assembly> KKBFJHIJKJD = null)
	{
		this.HOGCADMMPNL = HOGCADMMPNL;
		PGHPAJCEDGA = new LMLHAEDHAJJ(ref this.HOGCADMMPNL);
		PGHPAJCEDGA.HLAMHKPBGPM(KIAOPHKEFLG);
		PGHPAJCEDGA.NJMEKKFBGEA(KKBFJHIJKJD);
		MethodInfo method = FIOLJEINFDA.GetMethod("Invoke");
		NMGGODBFLDB = (from p in method.GetParameters()
			select p.ParameterType).ToArray();
		IEMGFHKLDOL = method.ReturnType;
	}

	private void CGLCBDBFKKA()
	{
		if (!HOGCADMMPNL.Any((NMACNIOGHKJ p) => p.GPNEDNDNELJ == HJAGEPFGBJC.LambdaPrefix))
		{
			return;
		}
		NMACNIOGHKJ nMACNIOGHKJ = HOGCADMMPNL.MCHDLFOLIFB();
		if (nMACNIOGHKJ.GPNEDNDNELJ == HJAGEPFGBJC.OpenParen)
		{
			IList<NMACNIOGHKJ> list = HOGCADMMPNL.JOIMNLCEKMI((NMACNIOGHKJ p) => p.GPNEDNDNELJ == HJAGEPFGBJC.CloseParen);
			list.RemoveAt(list.Count - 1);
			if (list.Any((NMACNIOGHKJ p) => p.GPNEDNDNELJ == HJAGEPFGBJC.OpenParen))
			{
				throw new FIGDPMNOMJK();
			}
			if (!HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.LambdaPrefix))
			{
				HOGCADMMPNL.JILPEABJIEJ(-1);
				return;
			}
			BDFKENFOELN(list).BIGIHOBPKKB((KALLHLOCMJH PDHMIFOADMN, int LMOJOLOLOCJ) =>
			{
				if (PDHMIFOADMN.GHFMPLPDNOL)
				{
					CMIICDBGBAD.Add(Expression.Parameter(PGHPAJCEDGA.EHDNNEELLOF(NMACNIOGHKJ.MEKONCAOKFG(PDHMIFOADMN.NLCEOGLCJCH)), NMACNIOGHKJ.MEKONCAOKFG(PDHMIFOADMN.GCHCBHBKPML)));
				}
				else
				{
					CMIICDBGBAD.Add(Expression.Parameter(NMGGODBFLDB[LMOJOLOLOCJ], NMACNIOGHKJ.MEKONCAOKFG(PDHMIFOADMN.GCHCBHBKPML)));
				}
			});
		}
		else if (nMACNIOGHKJ.GPNEDNDNELJ == HJAGEPFGBJC.Identifier && (char.IsLetter(nMACNIOGHKJ.ODABMLGKIBL.get_Chars(0)) || nMACNIOGHKJ.ODABMLGKIBL.get_Chars(0) == '_') && !(nMACNIOGHKJ.ODABMLGKIBL == "true") && !(nMACNIOGHKJ.ODABMLGKIBL == "false") && !(nMACNIOGHKJ.ODABMLGKIBL == "null") && !(nMACNIOGHKJ.ODABMLGKIBL == "sizeof") && !(nMACNIOGHKJ.ODABMLGKIBL == "new") && !(nMACNIOGHKJ.ODABMLGKIBL == "typeof"))
		{
			if (!HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.LambdaPrefix))
			{
				HOGCADMMPNL.JILPEABJIEJ(-1);
				return;
			}
			CMIICDBGBAD.Add(Expression.Parameter(NMGGODBFLDB[0], nMACNIOGHKJ.ODABMLGKIBL));
		}
		if (CMIICDBGBAD.Count != NMGGODBFLDB.Length)
		{
			throw new ApplicationException("The count of parameters is not equal.");
		}
	}

	public LambdaExpression OBPFBAOFELF()
	{
		CGLCBDBFKKA();
		return Expression.Lambda(DHHKBIHHKBA().EOKMEBKMKNC, CMIICDBGBAD);
	}

	public Expression<T> OBPFBAOFELF<T>()
	{
		CGLCBDBFKKA();
		return Expression.Lambda<T>(DHHKBIHHKBA().EOKMEBKMKNC, CMIICDBGBAD);
	}

	private Expression BCBNJBDIKJE(AJBBIHPNKBA PLDNADKNAIA, NMACNIOGHKJ FLJLLILPOHI, int JJDBINEHHEK)
	{
		Expression expression = null;
		string text = FLJLLILPOHI.ODABMLGKIBL;
		if (!(text == "is"))
		{
			if (text == "as")
			{
				return Expression.TypeAs(PLDNADKNAIA.EOKMEBKMKNC, PGHPAJCEDGA.FNFLHOLFOJF());
			}
			throw new FIGDPMNOMJK();
		}
		return Expression.TypeIs(PLDNADKNAIA.EOKMEBKMKNC, PGHPAJCEDGA.FNFLHOLFOJF());
	}

	private static Expression AKMFIIMIIIJ(AJBBIHPNKBA PLDNADKNAIA, AJBBIHPNKBA KOKKONFAHHP)
	{
		if (PLDNADKNAIA.EOKMEBKMKNC.Type != KOKKONFAHHP.EOKMEBKMKNC.Type && (PLDNADKNAIA.EOKMEBKMKNC.Type.ToString() == "Int64" || PLDNADKNAIA.EOKMEBKMKNC.Type.ToString() == "System.Int64"))
		{
			KOKKONFAHHP.EOKMEBKMKNC = Expression.Convert(KOKKONFAHHP.EOKMEBKMKNC, PLDNADKNAIA.EOKMEBKMKNC.Type);
		}
		return Expression.Equal(PLDNADKNAIA.EOKMEBKMKNC, KOKKONFAHHP.EOKMEBKMKNC);
	}

	private AJBBIHPNKBA GLOOEPIOHBO(int JJDBINEHHEK, AJBBIHPNKBA KLKGCBMHDBM)
	{
		AJBBIHPNKBA MDANKFBCFDK = KLKGCBMHDBM;
		NMACNIOGHKJ fLJLLILPOHI = HOGCADMMPNL.MCHDLFOLIFB();
		switch (fLJLLILPOHI.GPNEDNDNELJ)
		{
		case HJAGEPFGBJC.End:
		case HJAGEPFGBJC.CloseParen:
		case HJAGEPFGBJC.CloseBracket:
		case HJAGEPFGBJC.CloseBrace:
			MDANKFBCFDK.EFPFDKIPDNN = true;
			break;
		case HJAGEPFGBJC.Dot:
		{
			fLJLLILPOHI = HOGCADMMPNL.MCHDLFOLIFB().PPCEDADICMA(HJAGEPFGBJC.Identifier);
			Type[] array = Type.EmptyTypes;
			if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.LessThan))
			{
				int index = HOGCADMMPNL.Index;
				array = PKNGBLGCNKC();
				if (array.Length == 0)
				{
					HOGCADMMPNL.JILPEABJIEJ(index);
				}
			}
			if ((array.Length != 0 && HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.LessThan)) || HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.OpenParen))
			{
				Expression[] array2 = BADEOJPNBBD().ToArray();
				MethodInfo method = JANHAAGBLDJ(MDANKFBCFDK.EOKMEBKMKNC.Type, fLJLLILPOHI.ODABMLGKIBL, array2, OOPHMKOMPIL: false, array);
				MDANKFBCFDK.EOKMEBKMKNC = Expression.Call(MDANKFBCFDK.EOKMEBKMKNC, method, array2);
				break;
			}
			MemberInfo memberInfo = MDANKFBCFDK.EOKMEBKMKNC.Type.GetMember(fLJLLILPOHI.ODABMLGKIBL)[0];
			if (memberInfo.MemberType == MemberTypes.Property)
			{
				MDANKFBCFDK.EOKMEBKMKNC = Expression.Property(MDANKFBCFDK.EOKMEBKMKNC, (PropertyInfo)memberInfo);
			}
			else
			{
				MDANKFBCFDK.EOKMEBKMKNC = Expression.Field(MDANKFBCFDK.EOKMEBKMKNC, (FieldInfo)memberInfo);
			}
			break;
		}
		case HJAGEPFGBJC.Plus:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			if (MDANKFBCFDK.EOKMEBKMKNC.Type == typeof(string) || aJBBIHPNKBA.EOKMEBKMKNC.Type == typeof(string))
			{
				MDANKFBCFDK.EOKMEBKMKNC = Expression.Call(typeof(string).GetMethod("Concat", new Type[2]
				{
					typeof(object),
					typeof(object)
				}), Expression.Convert(MDANKFBCFDK.EOKMEBKMKNC, typeof(object)), Expression.Convert(aJBBIHPNKBA.EOKMEBKMKNC, typeof(object)));
				MDANKFBCFDK.EFPFDKIPDNN = MDANKFBCFDK.EFPFDKIPDNN || aJBBIHPNKBA.EFPFDKIPDNN;
			}
			else
			{
				ECOFFHDCNNB(ref MDANKFBCFDK, ref aJBBIHPNKBA, Expression.Add);
			}
			break;
		}
		case HJAGEPFGBJC.Minus:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			ECOFFHDCNNB(ref MDANKFBCFDK, ref aJBBIHPNKBA, Expression.Subtract);
			break;
		}
		case HJAGEPFGBJC.Asterisk:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			ECOFFHDCNNB(ref MDANKFBCFDK, ref aJBBIHPNKBA, Expression.Multiply);
			break;
		}
		case HJAGEPFGBJC.Slash:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			ECOFFHDCNNB(ref MDANKFBCFDK, ref aJBBIHPNKBA, Expression.Divide);
			break;
		}
		case HJAGEPFGBJC.Percent:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			ECOFFHDCNNB(ref MDANKFBCFDK, ref aJBBIHPNKBA, Expression.Modulo);
			break;
		}
		case HJAGEPFGBJC.OpenBracket:
		{
			if (MDANKFBCFDK.EOKMEBKMKNC.Type.IsArray)
			{
				MDANKFBCFDK.EOKMEBKMKNC = Expression.ArrayIndex(MDANKFBCFDK.EOKMEBKMKNC, DHHKBIHHKBA(JJDBINEHHEK).EOKMEBKMKNC);
				break;
			}
			string name = "Item";
			DefaultMemberAttribute defaultMemberAttribute = MDANKFBCFDK.EOKMEBKMKNC.Type.GetCustomAttributes(typeof(DefaultMemberAttribute), inherit: true).Cast<DefaultMemberAttribute>().SingleOrDefault();
			if (defaultMemberAttribute != null)
			{
				name = defaultMemberAttribute.MemberName;
			}
			MethodInfo getMethod = MDANKFBCFDK.EOKMEBKMKNC.Type.GetProperty(name).GetGetMethod();
			Expression[] arguments = BADEOJPNBBD(HLEOAHDLCJO: true).ToArray();
			MDANKFBCFDK.EOKMEBKMKNC = Expression.Call(MDANKFBCFDK.EOKMEBKMKNC, getMethod, arguments);
			break;
		}
		case HJAGEPFGBJC.DoubleEqual:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = AKMFIIMIIIJ(MDANKFBCFDK, aJBBIHPNKBA);
			break;
		}
		case HJAGEPFGBJC.ExclamationEqual:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.NotEqual(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.GreaterThan:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.GreaterThan(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.GreaterThanEqual:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.GreaterThanOrEqual(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.LessThan:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.LessThan(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.LessThanEqual:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.LessThanOrEqual(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.Identifier:
			MDANKFBCFDK.EOKMEBKMKNC = BCBNJBDIKJE(MDANKFBCFDK, fLJLLILPOHI, JJDBINEHHEK);
			break;
		case HJAGEPFGBJC.DoubleAmphersand:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.AndAlso(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.DoubleBar:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			MDANKFBCFDK.EOKMEBKMKNC = Expression.OrElse(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.Question:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA();
			HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.Colon, LMCIONGHGMK: true);
			AJBBIHPNKBA aJBBIHPNKBA2 = DHHKBIHHKBA();
			MDANKFBCFDK.EOKMEBKMKNC = Expression.Condition(MDANKFBCFDK.EOKMEBKMKNC, aJBBIHPNKBA.EOKMEBKMKNC, aJBBIHPNKBA2.EOKMEBKMKNC);
			break;
		}
		case HJAGEPFGBJC.DoubleQuestion:
		{
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA(JJDBINEHHEK);
			BinaryExpression test = Expression.Equal(MDANKFBCFDK.EOKMEBKMKNC, Expression.Constant(null, MDANKFBCFDK.EOKMEBKMKNC.Type));
			MDANKFBCFDK.EOKMEBKMKNC = Expression.Condition(test, aJBBIHPNKBA.EOKMEBKMKNC, MDANKFBCFDK.EOKMEBKMKNC);
			break;
		}
		default:
			throw new FIGDPMNOMJK();
		}
		return MDANKFBCFDK;
	}

	[IteratorStateMachine(typeof(NOLMNDCLGJE))]
	private IEnumerable<MemberBinding> PGNNIDHLODI(Type PAPJDGEPNMB)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NOLMNDCLGJE(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__type = PAPJDGEPNMB
		};
	}

	private void ECOFFHDCNNB(ref AJBBIHPNKBA MDANKFBCFDK, ref AJBBIHPNKBA KOKKONFAHHP, Func<Expression, Expression, BinaryExpression> LDGMPMNJILM)
	{
		if (MDANKFBCFDK.EOKMEBKMKNC.Type != KOKKONFAHHP.EOKMEBKMKNC.Type)
		{
			int num = BFGIBMBGJHB.BMIGNLBMAOP(MDANKFBCFDK.EOKMEBKMKNC.Type);
			int num2 = BFGIBMBGJHB.BMIGNLBMAOP(KOKKONFAHHP.EOKMEBKMKNC.Type);
			if (num > num2)
			{
				KOKKONFAHHP.EOKMEBKMKNC = Expression.Convert(KOKKONFAHHP.EOKMEBKMKNC, MDANKFBCFDK.EOKMEBKMKNC.Type);
			}
			else
			{
				MDANKFBCFDK.EOKMEBKMKNC = Expression.Convert(MDANKFBCFDK.EOKMEBKMKNC, KOKKONFAHHP.EOKMEBKMKNC.Type);
			}
		}
		MDANKFBCFDK.EOKMEBKMKNC = LDGMPMNJILM(MDANKFBCFDK.EOKMEBKMKNC, KOKKONFAHHP.EOKMEBKMKNC);
		MDANKFBCFDK.EFPFDKIPDNN = MDANKFBCFDK.EFPFDKIPDNN || KOKKONFAHHP.EFPFDKIPDNN;
	}

	private unsafe AJBBIHPNKBA FOOCOKNKPEG(NMACNIOGHKJ FLJLLILPOHI)
	{
		HCACDIKCMCF CS_0024_003C_003E8__locals12 = new HCACDIKCMCF();
		CS_0024_003C_003E8__locals12.token = FLJLLILPOHI;
		AJBBIHPNKBA result = AJBBIHPNKBA.KCACOICILOO;
		switch (CS_0024_003C_003E8__locals12.token.ODABMLGKIBL)
		{
		case "true":
			result.EOKMEBKMKNC = Expression.Constant(true);
			break;
		case "false":
			result.EOKMEBKMKNC = Expression.Constant(false);
			break;
		case "null":
			result.EOKMEBKMKNC = Expression.Constant(null);
			break;
		case "sizeof":
			if (HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.OpenParen))
			{
				result.EOKMEBKMKNC = Expression.Constant(Marshal.SizeOf(PGHPAJCEDGA.FNFLHOLFOJF()));
				HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.CloseParen);
				break;
			}
			throw new FIGDPMNOMJK();
		case "typeof":
			if (HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.OpenParen))
			{
				result.EOKMEBKMKNC = Expression.Constant(PGHPAJCEDGA.FNFLHOLFOJF(), typeof(Type));
				HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.CloseParen);
				break;
			}
			throw new FIGDPMNOMJK();
		case "new":
		{
			Type type2 = PGHPAJCEDGA.FNFLHOLFOJF();
			CS_0024_003C_003E8__locals12.token = HOGCADMMPNL.MCHDLFOLIFB();
			if (CS_0024_003C_003E8__locals12.token.GPNEDNDNELJ == HJAGEPFGBJC.OpenParen || CS_0024_003C_003E8__locals12.token.GPNEDNDNELJ == HJAGEPFGBJC.OpenBrace)
			{
				if (CS_0024_003C_003E8__locals12.token.GPNEDNDNELJ == HJAGEPFGBJC.OpenParen)
				{
					CDKOJFNPJIH CS_0024_003C_003E8__locals14 = new CDKOJFNPJIH();
					Expression[] array3 = BADEOJPNBBD(HLEOAHDLCJO: true).ToArray();
					CS_0024_003C_003E8__locals14.paramTypes = ((IEnumerable<Expression>)array3).Select((Func<Expression, Type>)((Expression m) =>
					{
						//IL_0003: Invalid comparison between Unknown and I4
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0004: Stack underflow*/ < (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 4;
						/*Error: End of method reached without returning.*/;
					})).ToArray();
					(from p in type2.GetConstructors()
						select new
						{
							Parameters = (from r in p.GetParameters()
								select r.ParameterType).ToArray(),
							Constructor = p
						}).ToArray();
					ConstructorInfo constructorInfo = (from p in type2.GetConstructors()
						select new
						{
							Parameters = (from r in p.GetParameters()
								select r.ParameterType).ToArray(),
							Constructor = p
						} into p
						where p.Parameters.Length == CS_0024_003C_003E8__locals14.paramTypes.Length
						select p).First(p => ((IEnumerable<Type>)p.Parameters).Select((Func<Type, Type>)((Type r) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Read out of bounds.*/;
					})).SequenceEqual(((IEnumerable<Type>)CS_0024_003C_003E8__locals14.paramTypes).Select((Func<Type, Type>)((Type r) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Read out of bounds.*/;
					})), new global::INCNMJKHMNB<Type>((Type x, Type y) => x.IsAssignableFrom(y) || y.IsAssignableFrom(x) || x == y))).Constructor;
					Expression[] arguments = (from p in constructorInfo.GetParameters()
						select p.ParameterType).Zip(array3, (Type x, Expression y) => new
					{
						Left = x,
						Right = y
					}).Select((p, i) => (p.Left.GFPGOGLCHAF() && p.Left != p.Right.Type) ? Expression.Convert(p.Right, p.Left.GFAALKBEMFL()) : p.Right).ToArray();
					result.EOKMEBKMKNC = Expression.New(constructorInfo, arguments);
				}
				else
				{
					result.EOKMEBKMKNC = Expression.New(type2.GetConstructor(Type.EmptyTypes));
				}
				if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.OpenBrace) || CS_0024_003C_003E8__locals12.token.GPNEDNDNELJ == HJAGEPFGBJC.OpenBrace)
				{
					if (CS_0024_003C_003E8__locals12.token.GPNEDNDNELJ == HJAGEPFGBJC.OpenParen)
					{
						HOGCADMMPNL.MCHDLFOLIFB();
					}
					if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.Equal, 2))
					{
						result.EOKMEBKMKNC = Expression.MemberInit((NewExpression)result.EOKMEBKMKNC, PGNNIDHLODI(type2).ToArray());
					}
					else
					{
						result.EOKMEBKMKNC = Expression.ListInit((NewExpression)result.EOKMEBKMKNC, BADEOJPNBBD().ToArray());
					}
				}
			}
			else
			{
				if (CS_0024_003C_003E8__locals12.token.GPNEDNDNELJ != HJAGEPFGBJC.OpenBracket)
				{
					throw new FIGDPMNOMJK();
				}
				Expression[] bounds = null;
				if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.CloseBracket))
				{
					HOGCADMMPNL.MCHDLFOLIFB();
				}
				else
				{
					bounds = BADEOJPNBBD().ToArray();
				}
				if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.OpenBrace))
				{
					result.EOKMEBKMKNC = Expression.NewArrayInit(type2, BADEOJPNBBD().ToArray());
				}
				else
				{
					result.EOKMEBKMKNC = Expression.NewArrayBounds(type2, bounds);
				}
			}
			break;
		}
		default:
		{
			if (CMIICDBGBAD.Any((ParameterExpression p) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}))
			{
				result.EOKMEBKMKNC = CMIICDBGBAD.First((ParameterExpression p) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
				break;
			}
			Type type = PGHPAJCEDGA.FNFLHOLFOJF(CS_0024_003C_003E8__locals12.token.ODABMLGKIBL);
			HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.Dot, LMCIONGHGMK: true);
			NMACNIOGHKJ iMBDBDFDNLH = HOGCADMMPNL.MCHDLFOLIFB();
			Type[] array = Type.EmptyTypes;
			if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.LessThan))
			{
				int index = HOGCADMMPNL.Index;
				array = PKNGBLGCNKC();
				if (array.Length == 0)
				{
					HOGCADMMPNL.JILPEABJIEJ(index);
				}
			}
			if (HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.OpenParen))
			{
				Expression[] array2 = BADEOJPNBBD().ToArray();
				MethodInfo method = JANHAAGBLDJ(type, NMACNIOGHKJ.MEKONCAOKFG(iMBDBDFDNLH), array2, OOPHMKOMPIL: true, array);
				result.EOKMEBKMKNC = Expression.Call(method, array2);
				break;
			}
			MemberInfo memberInfo = type.GetMember(NMACNIOGHKJ.MEKONCAOKFG(iMBDBDFDNLH))[0];
			if (memberInfo.MemberType == MemberTypes.Property)
			{
				result.EOKMEBKMKNC = Expression.Property(null, (PropertyInfo)memberInfo);
			}
			else
			{
				result.EOKMEBKMKNC = Expression.Field(null, (FieldInfo)memberInfo);
			}
			break;
		}
		}
		return result;
	}

	[IteratorStateMachine(typeof(JIIPMABOIEK))]
	private IEnumerable<Expression> BADEOJPNBBD(bool HLEOAHDLCJO = false)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JIIPMABOIEK(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__isReadPrefix = HLEOAHDLCJO
		};
	}

	private AJBBIHPNKBA DHHKBIHHKBA(int JJDBINEHHEK = 0)
	{
		AJBBIHPNKBA aJBBIHPNKBA = MKEGJJFJMCK(JJDBINEHHEK);
		int num = 0;
		NMACNIOGHKJ fLJLLILPOHI = HOGCADMMPNL.HNBLIDDFDFM();
		while (!aJBBIHPNKBA.EFPFDKIPDNN && (num = BFGIBMBGJHB.MNGHFHFLAAG(fLJLLILPOHI)) > JJDBINEHHEK)
		{
			aJBBIHPNKBA = GLOOEPIOHBO(num, aJBBIHPNKBA);
			fLJLLILPOHI = HOGCADMMPNL.HNBLIDDFDFM();
		}
		return aJBBIHPNKBA;
	}

	private KALLHLOCMJH[] BDFKENFOELN(IEnumerable<NMACNIOGHKJ> BPNAMLNEDMJ)
	{
		NMACNIOGHKJ nMACNIOGHKJ = new NMACNIOGHKJ
		{
			GPNEDNDNELJ = HJAGEPFGBJC.Comma,
			ODABMLGKIBL = ","
		};
		List<KALLHLOCMJH> list = new List<KALLHLOCMJH>();
		if (BPNAMLNEDMJ == null || !BPNAMLNEDMJ.Any())
		{
			return list.ToArray();
		}
		if (NMACNIOGHKJ.MEKONCAOKFG(BPNAMLNEDMJ.Last()) != NMACNIOGHKJ.MEKONCAOKFG(nMACNIOGHKJ))
		{
			List<NMACNIOGHKJ> list2 = BPNAMLNEDMJ.ToList();
			list2.Add(nMACNIOGHKJ);
			BPNAMLNEDMJ = list2;
		}
		NMACNIOGHKJ[] array = BPNAMLNEDMJ.ToArray();
		int num = 0;
		int num2 = 0;
		while ((num2 = Array.IndexOf(array, nMACNIOGHKJ, num)) != -1)
		{
			if (num2 == num + 1)
			{
				list.Add(new KALLHLOCMJH(null, array[num]));
			}
			else
			{
				if (num2 != num + 2)
				{
					throw new FIGDPMNOMJK();
				}
				list.Add(new KALLHLOCMJH(array[num], array[num + 1]));
			}
			num = num2 + 1;
		}
		return list.ToArray();
	}

	public MILLDNHJCKM(SymbolParseResult HOGCADMMPNL, Type[] NMGGODBFLDB)
	{
		this.HOGCADMMPNL = HOGCADMMPNL;
		PGHPAJCEDGA = new LMLHAEDHAJJ(ref this.HOGCADMMPNL);
		this.NMGGODBFLDB = NMGGODBFLDB;
	}

	private AJBBIHPNKBA MKEGJJFJMCK(int JJDBINEHHEK = 0)
	{
		AJBBIHPNKBA result = AJBBIHPNKBA.KCACOICILOO;
		NMACNIOGHKJ fLJLLILPOHI = HOGCADMMPNL.MCHDLFOLIFB();
		switch (fLJLLILPOHI.GPNEDNDNELJ)
		{
		case HJAGEPFGBJC.Identifier:
			result = FOOCOKNKPEG(fLJLLILPOHI);
			break;
		case HJAGEPFGBJC.StringLiteral:
			if (fLJLLILPOHI.ODABMLGKIBL.DMILCPDEDKK("\""))
			{
				result.EOKMEBKMKNC = Expression.Constant(fLJLLILPOHI.ODABMLGKIBL.Substring(1, fLJLLILPOHI.ODABMLGKIBL.Length - 2), typeof(string));
			}
			else if (fLJLLILPOHI.ODABMLGKIBL.DMILCPDEDKK("'"))
			{
				result.EOKMEBKMKNC = Expression.Constant(fLJLLILPOHI.ODABMLGKIBL.get_Chars(1), typeof(char));
			}
			break;
		case HJAGEPFGBJC.IntegerLiteral:
			result.EOKMEBKMKNC = Expression.Constant(int.Parse(fLJLLILPOHI.ODABMLGKIBL), typeof(int));
			break;
		case HJAGEPFGBJC.LongIntegerLiteral:
			result.EOKMEBKMKNC = Expression.Constant(long.Parse(NMDGIFHEAFA(fLJLLILPOHI.ODABMLGKIBL)), typeof(long));
			break;
		case HJAGEPFGBJC.RealLiteral:
			result.EOKMEBKMKNC = Expression.Constant(double.Parse(NMDGIFHEAFA(fLJLLILPOHI.ODABMLGKIBL)), typeof(double));
			break;
		case HJAGEPFGBJC.SingleRealLiteral:
			result.EOKMEBKMKNC = Expression.Constant(float.Parse(NMDGIFHEAFA(fLJLLILPOHI.ODABMLGKIBL)), typeof(float));
			break;
		case HJAGEPFGBJC.DecimalRealLiteral:
			result.EOKMEBKMKNC = Expression.Constant(decimal.Parse(NMDGIFHEAFA(fLJLLILPOHI.ODABMLGKIBL)), typeof(decimal));
			break;
		case HJAGEPFGBJC.Exclamation:
			result.EOKMEBKMKNC = Expression.Not(DHHKBIHHKBA(JJDBINEHHEK).EOKMEBKMKNC);
			break;
		case HJAGEPFGBJC.Plus:
		case HJAGEPFGBJC.Comma:
			result = DHHKBIHHKBA(JJDBINEHHEK);
			break;
		case HJAGEPFGBJC.Minus:
			result.EOKMEBKMKNC = Expression.Negate(DHHKBIHHKBA(JJDBINEHHEK).EOKMEBKMKNC);
			break;
		case HJAGEPFGBJC.OpenParen:
			result = NLNHJBEAEDJ();
			break;
		case HJAGEPFGBJC.CloseParen:
		case HJAGEPFGBJC.CloseBracket:
		case HJAGEPFGBJC.CloseBrace:
			result.EFPFDKIPDNN = true;
			break;
		default:
			throw new FIGDPMNOMJK();
		}
		return result;
	}

	private AJBBIHPNKBA NLNHJBEAEDJ()
	{
		int index = HOGCADMMPNL.Index;
		Type type = PGHPAJCEDGA.FNFLHOLFOJF(null, NLJOILIJPOH: true);
		if (type != null)
		{
			HOGCADMMPNL.GLKILKINNEK(HJAGEPFGBJC.CloseParen, LMCIONGHGMK: true);
			AJBBIHPNKBA aJBBIHPNKBA = DHHKBIHHKBA();
			return new AJBBIHPNKBA
			{
				EOKMEBKMKNC = Expression.Convert(aJBBIHPNKBA.EOKMEBKMKNC, type),
				EFPFDKIPDNN = aJBBIHPNKBA.EFPFDKIPDNN
			};
		}
		HOGCADMMPNL.JILPEABJIEJ(index);
		AJBBIHPNKBA result = DHHKBIHHKBA();
		if (!HOGCADMMPNL.NOIJJHDPKHL(HJAGEPFGBJC.End))
		{
			result.EFPFDKIPDNN = false;
		}
		return result;
	}

	private string NMDGIFHEAFA(string LGBKMADJNPD)
	{
		if (char.IsLetter(LGBKMADJNPD.Last()))
		{
			return LGBKMADJNPD.Substring(0, LGBKMADJNPD.Length - 1);
		}
		return LGBKMADJNPD;
	}

	private MemberAssignment EFAJNAJIBMI(PropertyInfo PDEEOEDOEGA, Expression GOLBJICPKEE)
	{
		Type propertyType = PDEEOEDOEGA.PropertyType;
		if (BFGIBMBGJHB.MECLEDEDMPC(propertyType))
		{
			int num = BFGIBMBGJHB.BMIGNLBMAOP(propertyType);
			int num2 = BFGIBMBGJHB.BMIGNLBMAOP(GOLBJICPKEE.Type);
			if (num > num2 || (num == num2 && propertyType.GFPGOGLCHAF()))
			{
				GOLBJICPKEE = Expression.Convert(GOLBJICPKEE, propertyType);
			}
		}
		return Expression.Bind(PDEEOEDOEGA, GOLBJICPKEE);
	}
}
