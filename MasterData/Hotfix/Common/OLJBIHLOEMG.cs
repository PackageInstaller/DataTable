using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

public class OLJBIHLOEMG : MHENBDMLMAE
{
	public class PIDNJEPEFPH : Expression, MHENBDMLMAE
	{
		[CompilerGenerated]
		private object NEEBBMGPBFL__BackingField;

		public override Type NLCEOGLCJCH
		{
			get
			{
				if (DNKINNAGKKE == null)
				{
					return typeof(object);
				}
				return DNKINNAGKKE.GetType();
			}
		}

		public sealed override ExpressionType IHAAMANEKNM => ExpressionType.Constant;

		public object DNKINNAGKKE
		{
			[CompilerGenerated]
			get
			{
				return NEEBBMGPBFL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NEEBBMGPBFL__BackingField = value;
			}
		}

		public virtual void Clear()
		{
			DNKINNAGKKE = null;
		}

		protected override Expression Accept(ExpressionVisitor AAPHJLMKHDC)
		{
			/*Error: Read out of bounds.*/;
		}

		public virtual void HEFNMPNECFI(object IMBDBDFDNLH)
		{
			DNKINNAGKKE = IMBDBDFDNLH;
		}
	}

	internal class KFDMJKMDKMH : PIDNJEPEFPH
	{
		private Type LMBBACCACKF;

		public sealed override Type NLCEOGLCJCH => LMBBACCACKF;

		public override void Clear()
		{
			base.Clear();
			LMBBACCACKF = null;
		}

		public void CEJLOKCKGEN(object IMBDBDFDNLH, Type PAPJDGEPNMB)
		{
			base.HEFNMPNECFI(IMBDBDFDNLH);
			LMBBACCACKF = PAPJDGEPNMB;
		}
	}

	[CompilerGenerated]
	private sealed class OGBMKBMFKBE
	{
		public NewExpression expr;

		internal object MJLMJNCGNGM(object[] args)
		{
			return expr.Constructor.Invoke(args);
		}

		public OGBMKBMFKBE()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	[CompilerGenerated]
	private sealed class NIBPABGBOHB
	{
		public LambdaExpression expr;

		public OLJBIHLOEMG _003C_003E4__this;

		public NIBPABGBOHB()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal object ACJCEKLCPII(object[] args)
		{
			return NNANHFAGKBI(expr, _003C_003E4__this.MHJJIJFELHB, args);
		}
	}

	[CompilerGenerated]
	private sealed class GDJCKKGNBFE
	{
		public Delegate toInvoke;

		internal object OENEOGNMFKH(object[] args)
		{
			return toInvoke.DynamicInvoke(args);
		}

		public GDJCKKGNBFE()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	[CompilerGenerated]
	private sealed class JBDBLMFCHIK
	{
		public MethodCallExpression expr;

		public object root;

		public JBDBLMFCHIK()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal object LJDOKBPNCPM(object[] args)
		{
			return expr.Method.Invoke(root, args);
		}
	}

	private HBPBNBAHENN MHJJIJFELHB;

	private static Dictionary<int, IDictionary> GDFMDFEPDIA = new Dictionary<int, IDictionary>(16);

	public Expression IPHLNEDNDHE(Expression ECIOFFPAHHJ)
	{
		if (ECIOFFPAHHJ == null)
		{
			return null;
		}
		switch (ECIOFFPAHHJ.NodeType)
		{
		case ExpressionType.ArrayLength:
		case ExpressionType.Convert:
		case ExpressionType.ConvertChecked:
		case ExpressionType.Negate:
		case ExpressionType.NegateChecked:
		case ExpressionType.Not:
		case ExpressionType.Quote:
		case ExpressionType.TypeAs:
			return BOEEPPLLOKM((UnaryExpression)ECIOFFPAHHJ);
		case ExpressionType.Add:
		case ExpressionType.AddChecked:
		case ExpressionType.And:
		case ExpressionType.AndAlso:
		case ExpressionType.ArrayIndex:
		case ExpressionType.Coalesce:
		case ExpressionType.Divide:
		case ExpressionType.Equal:
		case ExpressionType.ExclusiveOr:
		case ExpressionType.GreaterThan:
		case ExpressionType.GreaterThanOrEqual:
		case ExpressionType.LeftShift:
		case ExpressionType.LessThan:
		case ExpressionType.LessThanOrEqual:
		case ExpressionType.Modulo:
		case ExpressionType.Multiply:
		case ExpressionType.MultiplyChecked:
		case ExpressionType.NotEqual:
		case ExpressionType.Or:
		case ExpressionType.OrElse:
		case ExpressionType.RightShift:
		case ExpressionType.Subtract:
		case ExpressionType.SubtractChecked:
			return HFJGOPMMNMB((BinaryExpression)ECIOFFPAHHJ);
		case ExpressionType.Call:
			return PPMKAEAIABE((MethodCallExpression)ECIOFFPAHHJ);
		case ExpressionType.Invoke:
			return EEODKMPAFMA((InvocationExpression)ECIOFFPAHHJ);
		case ExpressionType.MemberAccess:
			return MCIJKPHMMGG((MemberExpression)ECIOFFPAHHJ);
		case ExpressionType.TypeIs:
			return KEGIFPCMLBD((TypeBinaryExpression)ECIOFFPAHHJ);
		case ExpressionType.Lambda:
			return FOLMPPBCEAD((LambdaExpression)ECIOFFPAHHJ);
		case ExpressionType.Conditional:
			return CEOAGBPMKGF((ConditionalExpression)ECIOFFPAHHJ);
		case ExpressionType.Constant:
			return EOBANCMPLLJ((ConstantExpression)ECIOFFPAHHJ);
		case ExpressionType.Parameter:
			return CBJKBEPNEOD((ParameterExpression)ECIOFFPAHHJ);
		case ExpressionType.New:
			return KGDKCNMMGNP((NewExpression)ECIOFFPAHHJ);
		default:
			throw new NotSupportedException(string.Concat("Expressions of type ", ECIOFFPAHHJ.Type, " are not supported."));
		}
	}

	private Expression MCIJKPHMMGG(MemberExpression ECIOFFPAHHJ)
	{
		object iIHMKDNGOAA = null;
		if (ECIOFFPAHHJ.Expression != null)
		{
			iIHMKDNGOAA = AOILEAPLGIB(ECIOFFPAHHJ.Expression);
			if (GFPGOGLCHAF(ECIOFFPAHHJ.Expression.Type))
			{
				return KMPNMEKECGM(OMGAIAALHBL(iIHMKDNGOAA, ECIOFFPAHHJ.Member, new Expression[0]), ECIOFFPAHHJ.Type);
			}
		}
		return KMPNMEKECGM(GMBACJEEACH(ECIOFFPAHHJ.Member, iIHMKDNGOAA));
	}

	private Expression BOEEPPLLOKM(UnaryExpression ECIOFFPAHHJ)
	{
		object obj = AOILEAPLGIB(ECIOFFPAHHJ.Operand);
		if (ECIOFFPAHHJ.IsLiftedToNull && obj == null)
		{
			return KMPNMEKECGM(null, ECIOFFPAHHJ.Type);
		}
		if (ECIOFFPAHHJ.Method != null)
		{
			Type parameterType = ECIOFFPAHHJ.Method.GetParameters()[0].ParameterType;
			if (obj == null && parameterType.IsValueType && !GFPGOGLCHAF(parameterType))
			{
				throw new InvalidOperationException("Cannot pass null into a conversion expecting a value type.");
			}
			return KMPNMEKECGM(ECIOFFPAHHJ.Method.Invoke(null, new object[1] { obj }), ECIOFFPAHHJ.Type);
		}
		Type type;
		Type type2;
		if (ECIOFFPAHHJ.IsLifted)
		{
			type = DDBGMABKNAC(ECIOFFPAHHJ.Operand.Type);
			type2 = DDBGMABKNAC(ECIOFFPAHHJ.Type);
		}
		else
		{
			type = ECIOFFPAHHJ.Operand.Type;
			type2 = ECIOFFPAHHJ.Type;
		}
		TypeCode typeCode = Type.GetTypeCode(type);
		object obj2 = null;
		switch (ECIOFFPAHHJ.NodeType)
		{
		case ExpressionType.TypeAs:
			return KMPNMEKECGM(ECIOFFPAHHJ.Type.IsInstanceOfType(obj) ? obj : null, ECIOFFPAHHJ.Type);
		case ExpressionType.Convert:
			return KMPNMEKECGM(BDECDKOIEJO(obj, type2), ECIOFFPAHHJ.Type);
		case ExpressionType.ConvertChecked:
			return KMPNMEKECGM(typeof(Convert).GetMethod("To" + type2.Name, new Type[1] { obj.GetType() }).Invoke(null, new object[1] { obj }), ECIOFFPAHHJ.Type);
		case ExpressionType.ArrayLength:
			return KMPNMEKECGM(((Array)obj).Length, ECIOFFPAHHJ.Type);
		case ExpressionType.Negate:
			switch (typeCode)
			{
			case TypeCode.SByte:
				obj2 = HODMINBMCPE(-(sbyte)obj, typeCode);
				break;
			case TypeCode.Byte:
				obj2 = HODMINBMCPE(-(byte)obj, typeCode);
				break;
			case TypeCode.Int16:
				obj2 = HODMINBMCPE(-(short)obj, typeCode);
				break;
			case TypeCode.UInt16:
				obj2 = HODMINBMCPE(-(ushort)obj, typeCode);
				break;
			case TypeCode.Int32:
				obj2 = HODMINBMCPE(-(int)obj, typeCode);
				break;
			case TypeCode.UInt32:
				obj2 = HODMINBMCPE(0L - (long)(uint)obj, typeCode);
				break;
			case TypeCode.Int64:
				obj2 = HODMINBMCPE(-(long)obj, typeCode);
				break;
			case TypeCode.Char:
				obj2 = HODMINBMCPE(0 - (char)obj, typeCode);
				break;
			case TypeCode.Single:
				obj2 = HODMINBMCPE(0f - (float)obj, typeCode);
				break;
			case TypeCode.Double:
				obj2 = HODMINBMCPE(0.0 - (double)obj, typeCode);
				break;
			case TypeCode.Decimal:
				obj2 = HODMINBMCPE(-(decimal)obj, typeCode);
				break;
			}
			break;
		case ExpressionType.NegateChecked:
			checked
			{
				switch (typeCode)
				{
				case TypeCode.SByte:
					obj2 = HODMINBMCPE(-(sbyte)obj, typeCode);
					break;
				case TypeCode.Byte:
					obj2 = HODMINBMCPE(-(byte)obj, typeCode);
					break;
				case TypeCode.Int16:
					obj2 = HODMINBMCPE(-(short)obj, typeCode);
					break;
				case TypeCode.UInt16:
					obj2 = HODMINBMCPE(-(ushort)obj, typeCode);
					break;
				case TypeCode.Int32:
					obj2 = HODMINBMCPE(-(int)obj, typeCode);
					break;
				case TypeCode.UInt32:
					obj2 = HODMINBMCPE(0L - unchecked((long)(uint)obj), typeCode);
					break;
				case TypeCode.Int64:
					obj2 = HODMINBMCPE(-(long)obj, typeCode);
					break;
				case TypeCode.Char:
					obj2 = HODMINBMCPE(0 - (char)obj, typeCode);
					break;
				case TypeCode.Single:
					obj2 = HODMINBMCPE(0f - (float)obj, typeCode);
					break;
				case TypeCode.Double:
					obj2 = HODMINBMCPE(0.0 - (double)obj, typeCode);
					break;
				case TypeCode.Decimal:
					obj2 = HODMINBMCPE(-(decimal)obj, typeCode);
					break;
				}
				break;
			}
		case ExpressionType.UnaryPlus:
			switch (typeCode)
			{
			case TypeCode.SByte:
				obj2 = HODMINBMCPE((int)(sbyte)obj, typeCode);
				break;
			case TypeCode.Byte:
				obj2 = HODMINBMCPE((int)(byte)obj, typeCode);
				break;
			case TypeCode.Int16:
				obj2 = HODMINBMCPE((int)(short)obj, typeCode);
				break;
			case TypeCode.UInt16:
				obj2 = HODMINBMCPE((int)(ushort)obj, typeCode);
				break;
			case TypeCode.Int32:
				obj2 = HODMINBMCPE((int)obj, typeCode);
				break;
			case TypeCode.UInt32:
				obj2 = HODMINBMCPE((uint)obj, typeCode);
				break;
			case TypeCode.Int64:
				obj2 = HODMINBMCPE((long)obj, typeCode);
				break;
			case TypeCode.Char:
				obj2 = HODMINBMCPE((int)(char)obj, typeCode);
				break;
			case TypeCode.Single:
				obj2 = HODMINBMCPE((float)obj, typeCode);
				break;
			case TypeCode.Double:
				obj2 = HODMINBMCPE((double)obj, typeCode);
				break;
			case TypeCode.Decimal:
				obj2 = HODMINBMCPE((decimal)obj, typeCode);
				break;
			}
			break;
		case ExpressionType.Not:
			switch (typeCode)
			{
			case TypeCode.SByte:
				obj2 = HODMINBMCPE(~(sbyte)obj, typeCode);
				break;
			case TypeCode.Byte:
				obj2 = HODMINBMCPE(~(byte)obj, typeCode);
				break;
			case TypeCode.Int16:
				obj2 = HODMINBMCPE(~(short)obj, typeCode);
				break;
			case TypeCode.UInt16:
				obj2 = HODMINBMCPE(~(ushort)obj, typeCode);
				break;
			case TypeCode.Int32:
				obj2 = HODMINBMCPE(~(int)obj, typeCode);
				break;
			case TypeCode.UInt32:
				obj2 = HODMINBMCPE(~(uint)obj, typeCode);
				break;
			case TypeCode.Int64:
				obj2 = HODMINBMCPE(~(long)obj, typeCode);
				break;
			case TypeCode.Char:
				obj2 = HODMINBMCPE(~(int)(char)obj, typeCode);
				break;
			case TypeCode.Boolean:
				obj2 = HODMINBMCPE(!(bool)obj, typeCode);
				break;
			}
			break;
		}
		if (obj2 != null)
		{
			return KMPNMEKECGM(obj2, ECIOFFPAHHJ.Type);
		}
		throw new NotSupportedException("Bad unary operation: " + ECIOFFPAHHJ);
	}

	public OLJBIHLOEMG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public Expression FOLMPPBCEAD(LambdaExpression ECIOFFPAHHJ)
	{
		NIBPABGBOHB nIBPABGBOHB = new NIBPABGBOHB();
		nIBPABGBOHB.expr = ECIOFFPAHHJ;
		nIBPABGBOHB._003C_003E4__this = this;
		return Expression.Constant((Func<object[], object>)((object[] args) => NNANHFAGKBI(nIBPABGBOHB.expr, nIBPABGBOHB._003C_003E4__this.MHJJIJFELHB, args)), typeof(Func<object[], object>));
	}

	private Type DDBGMABKNAC(Type GIANBBJADPH)
	{
		if (GFPGOGLCHAF(GIANBBJADPH))
		{
			return GIANBBJADPH.GetGenericArguments()[0];
		}
		return GIANBBJADPH;
	}

	internal static bool GFPGOGLCHAF(Type GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	private Expression EEODKMPAFMA(InvocationExpression ECIOFFPAHHJ)
	{
		GDJCKKGNBFE CS_0024_003C_003E8__locals2 = new GDJCKKGNBFE();
		CS_0024_003C_003E8__locals2.toInvoke = (Delegate)AOILEAPLGIB(ECIOFFPAHHJ.Expression);
		return KMPNMEKECGM(FICBHAFOGDI((object[] args) => CS_0024_003C_003E8__locals2.toInvoke.DynamicInvoke(args), ECIOFFPAHHJ.Arguments), (ECIOFFPAHHJ.Type == typeof(void)) ? typeof(object) : ECIOFFPAHHJ.Type);
	}

	private Expression CBJKBEPNEOD(ParameterExpression ECIOFFPAHHJ)
	{
		return KMPNMEKECGM(MHJJIJFELHB.JOKJKBCBJAG(ECIOFFPAHHJ), ECIOFFPAHHJ.Type);
	}

	private Expression HFJGOPMMNMB(BinaryExpression ECIOFFPAHHJ)
	{
		object obj = AOILEAPLGIB(ECIOFFPAHHJ.Left);
		object obj2 = AOILEAPLGIB(ECIOFFPAHHJ.Right);
		Type type = DDBGMABKNAC(ECIOFFPAHHJ.Left.Type);
		Type type2 = DDBGMABKNAC(ECIOFFPAHHJ.Right.Type);
		if (type.IsEnum && type == type2)
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			Type type3 = typeof(Nullable<>).MakeGenericType(underlyingType);
			return IPHLNEDNDHE(Expression.Convert(Expression.MakeBinary(ECIOFFPAHHJ.NodeType, Expression.Convert(ECIOFFPAHHJ.Left, type3), Expression.Convert(ECIOFFPAHHJ.Right, type3), ECIOFFPAHHJ.IsLiftedToNull, ECIOFFPAHHJ.Method, ECIOFFPAHHJ.Conversion), ECIOFFPAHHJ.Type));
		}
		object obj3 = null;
		if (!type.IsPrimitive && (ECIOFFPAHHJ.NodeType == ExpressionType.AndAlso || ECIOFFPAHHJ.NodeType == ExpressionType.OrElse))
		{
			MethodInfo method = type.GetMethod((ECIOFFPAHHJ.NodeType == ExpressionType.AndAlso) ? "op_False" : "op_True", new Type[1] { type });
			if (method != null && (bool)method.Invoke(null, new object[1] { obj }))
			{
				return KMPNMEKECGM(obj, ECIOFFPAHHJ.Type);
			}
			if (ECIOFFPAHHJ.IsLiftedToNull && obj2 == null)
			{
				return KMPNMEKECGM(null, ECIOFFPAHHJ.Type);
			}
			if (ECIOFFPAHHJ.Method != null)
			{
				return KMPNMEKECGM(ECIOFFPAHHJ.Method.Invoke(null, new object[2] { obj, obj2 }), ECIOFFPAHHJ.Type);
			}
		}
		if (ECIOFFPAHHJ.IsLiftedToNull && (ECIOFFPAHHJ.Left.Type == typeof(bool?) || ECIOFFPAHHJ.Left.Type == typeof(bool)) && (ECIOFFPAHHJ.Right.Type == typeof(bool?) || ECIOFFPAHHJ.Right.Type == typeof(bool)) && ECIOFFPAHHJ.Type == typeof(bool?) && (ECIOFFPAHHJ.NodeType == ExpressionType.And || ECIOFFPAHHJ.NodeType == ExpressionType.Or))
		{
			Func<bool?, bool?, bool?> func = null;
			switch (ECIOFFPAHHJ.NodeType)
			{
			case ExpressionType.And:
				func = (bool? l, bool? r) =>
				{
					bool? flag = l;
					bool? flag2 = r;
					return (flag != true && (flag2 == true || flag.HasValue)) ? flag : flag2;
				};
				break;
			case ExpressionType.Or:
				func = (bool? l, bool? r) =>
				{
					bool? flag = l;
					bool? flag2 = r;
					return (flag != true && (flag2 == true || flag.HasValue)) ? flag2 : flag;
				};
				break;
			}
			return KMPNMEKECGM(func.DynamicInvoke(obj, obj2), ECIOFFPAHHJ.Type);
		}
		if (ECIOFFPAHHJ.IsLiftedToNull)
		{
			if ((ECIOFFPAHHJ.Left.Type == typeof(bool?) || ECIOFFPAHHJ.Left.Type == typeof(bool)) && (ECIOFFPAHHJ.Right.Type == typeof(bool?) || ECIOFFPAHHJ.Right.Type == typeof(bool)))
			{
				if (ECIOFFPAHHJ.NodeType == ExpressionType.AndAlso && false.Equals(obj))
				{
					return KMPNMEKECGM(false, ECIOFFPAHHJ.Type);
				}
				if (ECIOFFPAHHJ.NodeType == ExpressionType.OrElse && true.Equals(obj))
				{
					return KMPNMEKECGM(true, ECIOFFPAHHJ.Type);
				}
			}
			if (obj == null || obj2 == null)
			{
				return KMPNMEKECGM(null, ECIOFFPAHHJ.Type);
			}
		}
		if (ECIOFFPAHHJ.IsLifted)
		{
			switch (ECIOFFPAHHJ.NodeType)
			{
			case ExpressionType.GreaterThan:
			case ExpressionType.GreaterThanOrEqual:
			case ExpressionType.LessThan:
			case ExpressionType.LessThanOrEqual:
				if (obj == null || obj2 == null)
				{
					return KMPNMEKECGM(false, ECIOFFPAHHJ.Type);
				}
				break;
			case ExpressionType.Equal:
				if (obj == null || obj2 == null)
				{
					return KMPNMEKECGM(obj == obj2, ECIOFFPAHHJ.Type);
				}
				break;
			case ExpressionType.NotEqual:
				if (obj == null || obj2 == null)
				{
					return KMPNMEKECGM(obj != obj2, ECIOFFPAHHJ.Type);
				}
				break;
			}
		}
		if (ECIOFFPAHHJ.Method != null)
		{
			obj3 = ECIOFFPAHHJ.Method.Invoke(null, new object[2] { obj, obj2 });
		}
		else if (ECIOFFPAHHJ.NodeType == ExpressionType.Coalesce)
		{
			if (obj != null)
			{
				obj3 = obj;
				if (ECIOFFPAHHJ.Conversion != null)
				{
					obj3 = NNANHFAGKBI(ECIOFFPAHHJ.Conversion, MHJJIJFELHB, obj3);
				}
			}
			else
			{
				obj3 = obj2;
			}
		}
		else if (ECIOFFPAHHJ.NodeType == ExpressionType.ArrayIndex)
		{
			obj3 = ((!(ECIOFFPAHHJ.Right.Type == typeof(int))) ? ((Array)obj).GetValue((long)obj2) : ((Array)obj).GetValue((int)obj2));
		}
		else
		{
			TypeCode typeCode = Type.GetTypeCode(type);
			obj3 = BDECDKOIEJO(OOCOEELOMPG(ECIOFFPAHHJ.NodeType, typeCode, obj, obj2), DDBGMABKNAC(ECIOFFPAHHJ.Type));
		}
		return KMPNMEKECGM(obj3, ECIOFFPAHHJ.Type);
	}

	public void Clear()
	{
		global::CBJBMMNFNCJ<HBPBNBAHENN>.ReleaseGlobal(MHJJIJFELHB);
	}

	private static object DCILEHCPNAP<T>()
	{
		switch (Type.GetTypeCode(typeof(T)))
		{
		case TypeCode.Boolean:
		case TypeCode.Char:
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
			return new EJFGGIBIDCB();
		case TypeCode.Int64:
			return new JLFCOHJMDAN();
		case TypeCode.UInt32:
			return new BJKFHLHPNDE();
		case TypeCode.UInt64:
			return new EIKMGPEKOFE();
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return EqualityComparer<T>.Default;
		default:
			return null;
		}
	}

	private Expression KGDKCNMMGNP(NewExpression ECIOFFPAHHJ)
	{
		OGBMKBMFKBE CS_0024_003C_003E8__locals4 = new OGBMKBMFKBE();
		CS_0024_003C_003E8__locals4.expr = ECIOFFPAHHJ;
		return KMPNMEKECGM(KELPEIIINKJ((object[] args) => CS_0024_003C_003E8__locals4.expr.Constructor.Invoke(args), CS_0024_003C_003E8__locals4.expr.Arguments), CS_0024_003C_003E8__locals4.expr.Type);
	}

	[CompilerGenerated]
	private object BDGLNMFJAKF(Expression ACCGGGPIHAM)
	{
		return AOILEAPLGIB(ACCGGGPIHAM);
	}

	private object OMGAIAALHBL(object IIHMKDNGOAA, MemberInfo KGKLMFJLFGB, IEnumerable<Expression> BAGHMHCNPFB)
	{
		object[] array = BAGHMHCNPFB.Select((Expression ACCGGGPIHAM) => AOILEAPLGIB(ACCGGGPIHAM)).ToArray();
		if (KGKLMFJLFGB.Name.Equals("HasValue"))
		{
			return IIHMKDNGOAA != null;
		}
		if (KGKLMFJLFGB.Name.Equals("Value"))
		{
			if (IIHMKDNGOAA == null)
			{
				throw new InvalidOperationException("Nullable object must have a value.");
			}
			return IIHMKDNGOAA;
		}
		if (KGKLMFJLFGB.Name.Equals("ToString"))
		{
			if (IIHMKDNGOAA == null)
			{
				return string.Empty;
			}
			return IIHMKDNGOAA.ToString();
		}
		if (KGKLMFJLFGB.Name.Equals("Equals"))
		{
			return object.Equals(IIHMKDNGOAA, array[0]);
		}
		if (KGKLMFJLFGB.Name.Equals("GetHashCode"))
		{
			if (IIHMKDNGOAA == null)
			{
				return 0;
			}
			return IIHMKDNGOAA.GetHashCode();
		}
		if (KGKLMFJLFGB.Name.Equals("GetValueOrDefault"))
		{
			if (IIHMKDNGOAA == null)
			{
				return array.FirstOrDefault();
			}
			return IIHMKDNGOAA;
		}
		throw new NotSupportedException("Cannot call on Nullable");
	}

	private static object OOCOEELOMPG(ExpressionType AINGDFGCNBF, TypeCode KPJGNNOMFAE, object MDANKFBCFDK, object KOKKONFAHHP)
	{
		switch (AINGDFGCNBF)
		{
		case ExpressionType.Add:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK + (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK + (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK + (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK + (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK + (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK + (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK + (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK + (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK + (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK + (float)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK + (double)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK + (decimal)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.AddChecked:
			checked
			{
				switch (KPJGNNOMFAE)
				{
				case TypeCode.SByte:
					return HODMINBMCPE((sbyte)MDANKFBCFDK + (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Byte:
					return HODMINBMCPE((byte)MDANKFBCFDK + (byte)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int16:
					return HODMINBMCPE((short)MDANKFBCFDK + (short)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt16:
					return HODMINBMCPE((ushort)MDANKFBCFDK + (ushort)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int32:
					return HODMINBMCPE((int)MDANKFBCFDK + (int)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt32:
					return HODMINBMCPE((uint)MDANKFBCFDK + (uint)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int64:
					return HODMINBMCPE((long)MDANKFBCFDK + (long)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt64:
					return HODMINBMCPE((ulong)MDANKFBCFDK + (ulong)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Char:
					return HODMINBMCPE((char)MDANKFBCFDK + (char)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Single:
					return HODMINBMCPE((float)MDANKFBCFDK + (float)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Double:
					return HODMINBMCPE((double)MDANKFBCFDK + (double)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Decimal:
					return HODMINBMCPE((decimal)MDANKFBCFDK + (decimal)KOKKONFAHHP, KPJGNNOMFAE);
				}
				break;
			}
		case ExpressionType.Subtract:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK - (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK - (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK - (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK - (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK - (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK - (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK - (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK - (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK - (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK - (float)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK - (double)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK - (decimal)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.SubtractChecked:
			checked
			{
				switch (KPJGNNOMFAE)
				{
				case TypeCode.SByte:
					return HODMINBMCPE((sbyte)MDANKFBCFDK - (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Byte:
					return HODMINBMCPE((byte)MDANKFBCFDK - (byte)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int16:
					return HODMINBMCPE((short)MDANKFBCFDK - (short)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt16:
					return HODMINBMCPE((ushort)MDANKFBCFDK - (ushort)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int32:
					return HODMINBMCPE((int)MDANKFBCFDK - (int)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt32:
					return HODMINBMCPE((uint)MDANKFBCFDK - (uint)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int64:
					return HODMINBMCPE((long)MDANKFBCFDK - (long)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt64:
					return HODMINBMCPE((ulong)MDANKFBCFDK - (ulong)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Char:
					return HODMINBMCPE((char)MDANKFBCFDK - (char)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Single:
					return HODMINBMCPE((float)MDANKFBCFDK - (float)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Double:
					return HODMINBMCPE((double)MDANKFBCFDK - (double)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Decimal:
					return HODMINBMCPE((decimal)MDANKFBCFDK - (decimal)KOKKONFAHHP, KPJGNNOMFAE);
				}
				break;
			}
		case ExpressionType.Multiply:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK * (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK * (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK * (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK * (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK * (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK * (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK * (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK * (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK * (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK * (float)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK * (double)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK * (decimal)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.MultiplyChecked:
			checked
			{
				switch (KPJGNNOMFAE)
				{
				case TypeCode.SByte:
					return HODMINBMCPE((sbyte)MDANKFBCFDK * (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Byte:
					return HODMINBMCPE((byte)MDANKFBCFDK * (byte)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int16:
					return HODMINBMCPE((short)MDANKFBCFDK * (short)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt16:
					return HODMINBMCPE((ushort)MDANKFBCFDK * (ushort)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int32:
					return HODMINBMCPE((int)MDANKFBCFDK * (int)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt32:
					return HODMINBMCPE((uint)MDANKFBCFDK * (uint)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Int64:
					return HODMINBMCPE((long)MDANKFBCFDK * (long)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.UInt64:
					return HODMINBMCPE((ulong)MDANKFBCFDK * (ulong)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Char:
					return HODMINBMCPE((char)MDANKFBCFDK * (char)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Single:
					return HODMINBMCPE((float)MDANKFBCFDK * (float)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Double:
					return HODMINBMCPE((double)MDANKFBCFDK * (double)KOKKONFAHHP, KPJGNNOMFAE);
				case TypeCode.Decimal:
					return HODMINBMCPE((decimal)MDANKFBCFDK * (decimal)KOKKONFAHHP, KPJGNNOMFAE);
				}
				break;
			}
		case ExpressionType.Divide:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK / (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK / (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK / (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK / (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK / (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK / (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK / (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK / (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK / (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK / (float)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK / (double)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK / (decimal)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.Modulo:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK % (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK % (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK % (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK % (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK % (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK % (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK % (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK % (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK % (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK % (float)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK % (double)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK % (decimal)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.And:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK & (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK & (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK & (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK & (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK & (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK & (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK & (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK & (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK & (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Boolean:
				return HODMINBMCPE((bool)MDANKFBCFDK & (bool)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.Or:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return Convert.ToByte(MDANKFBCFDK) | Convert.ToByte(KOKKONFAHHP);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK | (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK | (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK | (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK | (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK | (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK | (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK | (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK | (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Boolean:
				return HODMINBMCPE((bool)MDANKFBCFDK | (bool)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.ExclusiveOr:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK ^ (sbyte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK ^ (byte)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK ^ (short)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK ^ (ushort)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK ^ (int)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK ^ (uint)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK ^ (long)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK ^ (ulong)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK ^ (char)KOKKONFAHHP, KPJGNNOMFAE);
			case TypeCode.Boolean:
				return HODMINBMCPE((bool)MDANKFBCFDK ^ (bool)KOKKONFAHHP, KPJGNNOMFAE);
			}
			break;
		case ExpressionType.AndAlso:
			if (KPJGNNOMFAE == TypeCode.Boolean)
			{
				return HODMINBMCPE((bool)MDANKFBCFDK && (bool)KOKKONFAHHP, TypeCode.Boolean);
			}
			break;
		case ExpressionType.OrElse:
			if (KPJGNNOMFAE == TypeCode.Boolean)
			{
				return HODMINBMCPE((bool)MDANKFBCFDK || (bool)KOKKONFAHHP, TypeCode.Boolean);
			}
			break;
		case ExpressionType.Equal:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK == (sbyte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK == (byte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK == (short)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK == (ushort)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK == (int)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK == (uint)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK == (long)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK == (ulong)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK == (char)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK == (float)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK == (double)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK == (decimal)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Boolean:
				return HODMINBMCPE((bool)MDANKFBCFDK == (bool)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Object:
				return MDANKFBCFDK == KOKKONFAHHP;
			}
			break;
		case ExpressionType.NotEqual:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK != (sbyte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK != (byte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK != (short)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK != (ushort)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK != (int)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK != (uint)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK != (long)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK != (ulong)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK != (char)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK != (float)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK != (double)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK != (decimal)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Boolean:
				return HODMINBMCPE((bool)MDANKFBCFDK != (bool)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Object:
				return MDANKFBCFDK != KOKKONFAHHP;
			}
			break;
		case ExpressionType.LessThan:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK < (sbyte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK < (byte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK < (short)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK < (ushort)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK < (int)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK < (uint)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK < (long)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK < (ulong)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK < (char)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK < (float)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK < (double)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK < (decimal)KOKKONFAHHP, TypeCode.Boolean);
			}
			break;
		case ExpressionType.LessThanOrEqual:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK <= (sbyte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK <= (byte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK <= (short)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK <= (ushort)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK <= (int)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK <= (uint)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK <= (long)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK <= (ulong)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK <= (char)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK <= (float)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK <= (double)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK <= (decimal)KOKKONFAHHP, TypeCode.Boolean);
			}
			break;
		case ExpressionType.GreaterThan:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK > (sbyte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK > (byte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK > (short)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK > (ushort)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK > (int)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK > (uint)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK > (long)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK > (ulong)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK > (char)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK > (float)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK > (double)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK > (decimal)KOKKONFAHHP, TypeCode.Boolean);
			}
			break;
		case ExpressionType.GreaterThanOrEqual:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return HODMINBMCPE((sbyte)MDANKFBCFDK >= (sbyte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Byte:
				return HODMINBMCPE((byte)MDANKFBCFDK >= (byte)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int16:
				return HODMINBMCPE((short)MDANKFBCFDK >= (short)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt16:
				return HODMINBMCPE((ushort)MDANKFBCFDK >= (ushort)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int32:
				return HODMINBMCPE((int)MDANKFBCFDK >= (int)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt32:
				return HODMINBMCPE((uint)MDANKFBCFDK >= (uint)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Int64:
				return HODMINBMCPE((long)MDANKFBCFDK >= (long)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.UInt64:
				return HODMINBMCPE((ulong)MDANKFBCFDK >= (ulong)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Char:
				return HODMINBMCPE((char)MDANKFBCFDK >= (char)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Single:
				return HODMINBMCPE((float)MDANKFBCFDK >= (float)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Double:
				return HODMINBMCPE((double)MDANKFBCFDK >= (double)KOKKONFAHHP, TypeCode.Boolean);
			case TypeCode.Decimal:
				return HODMINBMCPE((decimal)MDANKFBCFDK >= (decimal)KOKKONFAHHP, TypeCode.Boolean);
			}
			break;
		case ExpressionType.RightShift:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return (sbyte)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.Byte:
				return (byte)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.Int16:
				return (short)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.UInt16:
				return (ushort)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.Int32:
				return (int)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.UInt32:
				return (uint)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.Int64:
				return (long)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.UInt64:
				return (ulong)MDANKFBCFDK >> (int)KOKKONFAHHP;
			case TypeCode.Char:
				return (int)(char)MDANKFBCFDK >> (int)KOKKONFAHHP;
			}
			break;
		case ExpressionType.LeftShift:
			switch (KPJGNNOMFAE)
			{
			case TypeCode.SByte:
				return (sbyte)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.Byte:
				return (byte)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.Int16:
				return (short)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.UInt16:
				return (ushort)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.Int32:
				return (int)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.UInt32:
				return (uint)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.Int64:
				return (long)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.UInt64:
				return (ulong)MDANKFBCFDK << (int)KOKKONFAHHP;
			case TypeCode.Char:
				return (int)((uint)(char)MDANKFBCFDK << (int)KOKKONFAHHP);
			}
			break;
		}
		throw new NotSupportedException(string.Concat("Expressions of type ", AINGDFGCNBF, " failed."));
	}

	private Expression KEGIFPCMLBD(TypeBinaryExpression ECIOFFPAHHJ)
	{
		return KMPNMEKECGM(HODMINBMCPE(ECIOFFPAHHJ.TypeOperand.IsInstanceOfType(AOILEAPLGIB(ECIOFFPAHHJ.Expression)), TypeCode.Boolean), ECIOFFPAHHJ.Type);
	}

	private static PIDNJEPEFPH KMPNMEKECGM(object IMBDBDFDNLH, Type PAPJDGEPNMB)
	{
		if (IMBDBDFDNLH == null)
		{
			if (PAPJDGEPNMB == typeof(object))
			{
				return KMPNMEKECGM(null);
			}
			if (!PAPJDGEPNMB.IsValueType || GFPGOGLCHAF(PAPJDGEPNMB))
			{
				KFDMJKMDKMH kFDMJKMDKMH = global::CBJBMMNFNCJ<KFDMJKMDKMH>.BPNNBLKPKGL();
				kFDMJKMDKMH.CEJLOKCKGEN(null, PAPJDGEPNMB);
				return kFDMJKMDKMH;
			}
		}
		else
		{
			Type type = IMBDBDFDNLH.GetType();
			if (PAPJDGEPNMB == type)
			{
				return KMPNMEKECGM(IMBDBDFDNLH);
			}
			if (PAPJDGEPNMB.IsAssignableFrom(type))
			{
				KFDMJKMDKMH kFDMJKMDKMH2 = global::CBJBMMNFNCJ<KFDMJKMDKMH>.BPNNBLKPKGL();
				kFDMJKMDKMH2.CEJLOKCKGEN(IMBDBDFDNLH, PAPJDGEPNMB);
				return kFDMJKMDKMH2;
			}
		}
		throw new Exception("??????");
	}

	private static void PDNJLBJAFLJ(PIDNJEPEFPH KIMNPBMIJDG)
	{
		if (KIMNPBMIJDG != null)
		{
			if (KIMNPBMIJDG is KFDMJKMDKMH obj)
			{
				global::CBJBMMNFNCJ<KFDMJKMDKMH>.ReleaseGlobal(obj);
			}
			else
			{
				global::CBJBMMNFNCJ<PIDNJEPEFPH>.ReleaseGlobal(KIMNPBMIJDG);
			}
		}
	}

	private object AOILEAPLGIB(Expression OCMDNBHCBEH)
	{
		Expression expression = IPHLNEDNDHE(OCMDNBHCBEH);
		object obj = null;
		if (expression is ConstantExpression constantExpression)
		{
			obj = constantExpression.Value;
		}
		else
		{
			if (!(expression is PIDNJEPEFPH pIDNJEPEFPH))
			{
				throw new Exception("???????????????xxx");
			}
			obj = pIDNJEPEFPH.DNKINNAGKKE;
			PDNJLBJAFLJ(pIDNJEPEFPH);
		}
		return obj;
	}

	private static object HODMINBMCPE<T>(T GIANBBJADPH, TypeCode KMBFEHMIEOI)
	{
		lock (GDFMDFEPDIA)
		{
			if (!GDFMDFEPDIA.TryGetValue((int)KMBFEHMIEOI, out var value))
			{
				value = new Dictionary<T, object>(1024, (IEqualityComparer<T>)DCILEHCPNAP<T>());
				GDFMDFEPDIA.Add((int)KMBFEHMIEOI, value);
			}
			IDictionary<T, object> dictionary = (IDictionary<T, object>)value;
			if (!dictionary.TryGetValue(GIANBBJADPH, out var value2))
			{
				value2 = GIANBBJADPH;
				dictionary.Add(GIANBBJADPH, value2);
			}
			return value2;
		}
	}

	private static object GMBACJEEACH(MemberInfo CBJNHMPKKCN, object IIHMKDNGOAA)
	{
		FieldInfo fieldInfo = CBJNHMPKKCN as FieldInfo;
		if (fieldInfo != null)
		{
			return fieldInfo.GetValue(IIHMKDNGOAA);
		}
		PropertyInfo propertyInfo = CBJNHMPKKCN as PropertyInfo;
		if (propertyInfo != null)
		{
			return propertyInfo.GetValue(IIHMKDNGOAA);
		}
		throw new NotSupportedException("Bad MemberInfo type.");
	}

	private object KELPEIIINKJ(Func<object[], object> MFFJFKEJCBF, IEnumerable<Expression> BAGHMHCNPFB)
	{
		object[] arg = BAGHMHCNPFB.Select((Expression ACCGGGPIHAM) => AOILEAPLGIB(ACCGGGPIHAM)).ToArray();
		return MFFJFKEJCBF(arg);
	}

	private static object NNANHFAGKBI(LambdaExpression ECIOFFPAHHJ, HBPBNBAHENN GPFGOBALKKM, params object[] FJOHFBDLKDH)
	{
		OLJBIHLOEMG oLJBIHLOEMG = global::CBJBMMNFNCJ<OLJBIHLOEMG>.BPNNBLKPKGL();
		oLJBIHLOEMG.MHJJIJFELHB = global::CBJBMMNFNCJ<HBPBNBAHENN>.BPNNBLKPKGL();
		oLJBIHLOEMG.MHJJIJFELHB.BJCNBBJMMDG(GPFGOBALKKM);
		for (int i = 0; i < ECIOFFPAHHJ.Parameters.Count && i < FJOHFBDLKDH.Length; i++)
		{
			oLJBIHLOEMG.MHJJIJFELHB.HBADCEFODGB(ECIOFFPAHHJ.Parameters.get_Item(i), FJOHFBDLKDH[i]);
		}
		object result = oLJBIHLOEMG.AOILEAPLGIB(ECIOFFPAHHJ.Body);
		global::CBJBMMNFNCJ<OLJBIHLOEMG>.ReleaseGlobal(oLJBIHLOEMG);
		return result;
	}

	private object FICBHAFOGDI(Func<object[], object> MFFJFKEJCBF, IEnumerable<Expression> BAGHMHCNPFB)
	{
		object[] arg = BAGHMHCNPFB.Select((Expression ACCGGGPIHAM) => AOILEAPLGIB(ACCGGGPIHAM)).ToArray();
		return MFFJFKEJCBF(arg);
	}

	[CompilerGenerated]
	private object IBHAIOHDGEF(Expression ACCGGGPIHAM)
	{
		return AOILEAPLGIB(ACCGGGPIHAM);
	}

	private static PIDNJEPEFPH KMPNMEKECGM(object IMBDBDFDNLH)
	{
		PIDNJEPEFPH pIDNJEPEFPH = global::CBJBMMNFNCJ<PIDNJEPEFPH>.BPNNBLKPKGL();
		pIDNJEPEFPH.HEFNMPNECFI(IMBDBDFDNLH);
		return pIDNJEPEFPH;
	}

	private static object BDECDKOIEJO(object IMBDBDFDNLH, Type PDJHNIDNJJB)
	{
		if (!(IMBDBDFDNLH is IConvertible convertible))
		{
			throw new Exception("没办法转换？");
		}
		TypeCode typeCode = Type.GetTypeCode(PDJHNIDNJJB);
		return typeCode switch
		{
			TypeCode.Boolean => HODMINBMCPE(convertible.ToBoolean(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Byte => HODMINBMCPE(convertible.ToByte(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Char => HODMINBMCPE(convertible.ToChar(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Decimal => HODMINBMCPE(convertible.ToDecimal(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Double => HODMINBMCPE(convertible.ToDouble(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Int16 => HODMINBMCPE(convertible.ToInt16(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Int32 => HODMINBMCPE(convertible.ToInt32(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Int64 => HODMINBMCPE(convertible.ToInt64(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.SByte => HODMINBMCPE(convertible.ToSByte(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.Single => HODMINBMCPE(convertible.ToSingle(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.UInt16 => HODMINBMCPE(convertible.ToUInt16(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.UInt32 => HODMINBMCPE(convertible.ToUInt32(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.UInt64 => HODMINBMCPE(convertible.ToUInt64(CultureInfo.CurrentCulture), typeCode), 
			TypeCode.String => convertible.ToString(CultureInfo.CurrentCulture), 
			TypeCode.Object => IMBDBDFDNLH, 
			_ => convertible.ToType(PDJHNIDNJJB, CultureInfo.CurrentCulture), 
		};
	}

	[CompilerGenerated]
	private object FKNGBMILLLP(Expression ACCGGGPIHAM)
	{
		return AOILEAPLGIB(ACCGGGPIHAM);
	}

	private Expression CEOAGBPMKGF(ConditionalExpression ECIOFFPAHHJ)
	{
		if (!(bool)AOILEAPLGIB(ECIOFFPAHHJ.Test))
		{
			return IPHLNEDNDHE(ECIOFFPAHHJ.IfFalse);
		}
		return IPHLNEDNDHE(ECIOFFPAHHJ.IfTrue);
	}

	private Expression PPMKAEAIABE(MethodCallExpression ECIOFFPAHHJ)
	{
		JBDBLMFCHIK CS_0024_003C_003E8__locals16 = new JBDBLMFCHIK();
		CS_0024_003C_003E8__locals16.expr = ECIOFFPAHHJ;
		if (CS_0024_003C_003E8__locals16.expr.Method.IsStatic)
		{
			CS_0024_003C_003E8__locals16.root = null;
		}
		else
		{
			CS_0024_003C_003E8__locals16.root = AOILEAPLGIB(CS_0024_003C_003E8__locals16.expr.Object);
			if (CS_0024_003C_003E8__locals16.expr.Object != null && GFPGOGLCHAF(CS_0024_003C_003E8__locals16.expr.Object.Type))
			{
				return KMPNMEKECGM(OMGAIAALHBL(CS_0024_003C_003E8__locals16.root, CS_0024_003C_003E8__locals16.expr.Method, CS_0024_003C_003E8__locals16.expr.Arguments), CS_0024_003C_003E8__locals16.expr.Type);
			}
		}
		return KMPNMEKECGM(FICBHAFOGDI((object[] args) => CS_0024_003C_003E8__locals16.expr.Method.Invoke(CS_0024_003C_003E8__locals16.root, args), CS_0024_003C_003E8__locals16.expr.Arguments), (CS_0024_003C_003E8__locals16.expr.Type == typeof(void)) ? typeof(object) : CS_0024_003C_003E8__locals16.expr.Type);
	}

	public static object OHPBGNFGAIO(LambdaExpression ECIOFFPAHHJ, params object[] FJOHFBDLKDH)
	{
		return NNANHFAGKBI(ECIOFFPAHHJ, null, FJOHFBDLKDH);
	}

	private Expression EOBANCMPLLJ(ConstantExpression ECIOFFPAHHJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
