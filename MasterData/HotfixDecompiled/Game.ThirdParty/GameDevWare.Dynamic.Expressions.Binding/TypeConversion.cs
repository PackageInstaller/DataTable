namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal sealed class TypeConversion
	{
		public const float QUALITY_SAME_TYPE = 1f;

		public const float QUALITY_INHERITANCE_HIERARCHY = 0.9f;

		public const float QUALITY_IN_PLACE_CONVERSION = 0.7f;

		public const float QUALITY_IMPLICIT_CONVERSION = 0.5f;

		public const float QUALITY_NUMBER_EXPANSION = 0.5f;

		public const float QUALITY_PRECISION_CONVERSION = 0.4f;

		public const float QUALITY_EXPLICIT_CONVERSION = 0f;

		public const float QUALITY_NO_CONVERSION = 0f;

		private static readonly Dictionary<TypeTuple2, TypeConversion> Conversions;

		public readonly float Quality;

		public readonly bool IsNatural;

		public readonly MemberDescription Implicit;

		public readonly MemberDescription Explicit;

		static TypeConversion()
		{
			Conversions = new Dictionary<TypeTuple2, TypeConversion>(EqualityComparer<TypeTuple2>.Default);
			SetNaturalConversion(0.5f, typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(byte), typeof(ushort), typeof(short), typeof(uint), typeof(int), typeof(long), typeof(ulong), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(char), typeof(ushort), typeof(uint), typeof(int), typeof(long), typeof(ulong), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(ushort), typeof(uint), typeof(int), typeof(long), typeof(ulong), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(uint), typeof(long), typeof(ulong), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(ulong), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(sbyte), typeof(short), typeof(int), typeof(long), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(short), typeof(int), typeof(long), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(int), typeof(long), typeof(float), typeof(double));
			SetNaturalConversion(0.5f, typeof(long), typeof(float), typeof(double));
			SetNaturalConversion(0f, typeof(double), typeof(float), typeof(long), typeof(ulong), typeof(int), typeof(uint), typeof(short), typeof(char), typeof(ushort), typeof(sbyte), typeof(byte));
			SetNaturalConversion(0f, typeof(float), typeof(long), typeof(ulong), typeof(int), typeof(uint), typeof(short), typeof(char), typeof(ushort), typeof(sbyte), typeof(byte));
			SetNaturalConversion(0f, typeof(byte), typeof(sbyte));
			SetNaturalConversion(0f, typeof(char), typeof(sbyte), typeof(byte));
			SetNaturalConversion(0.5f, typeof(ushort), typeof(char), typeof(short), typeof(byte), typeof(sbyte));
			SetNaturalConversion(0.5f, typeof(uint), typeof(int), typeof(char), typeof(ushort), typeof(short), typeof(byte), typeof(sbyte));
			SetNaturalConversion(0.5f, typeof(ulong), typeof(long), typeof(uint), typeof(int), typeof(char), typeof(ushort), typeof(short), typeof(byte), typeof(sbyte));
			SetNaturalConversion(0f, typeof(sbyte), typeof(ulong), typeof(uint), typeof(char), typeof(ushort), typeof(byte));
			SetNaturalConversion(0f, typeof(short), typeof(ulong), typeof(uint), typeof(char), typeof(ushort), typeof(sbyte), typeof(byte));
			SetNaturalConversion(0f, typeof(int), typeof(ulong), typeof(uint), typeof(short), typeof(char), typeof(ushort), typeof(sbyte), typeof(byte));
			SetNaturalConversion(0f, typeof(long), typeof(ulong), typeof(int), typeof(uint), typeof(short), typeof(char), typeof(ushort), typeof(sbyte), typeof(byte));
		}

		public TypeConversion(float quality, bool isNatural, MemberDescription implicitConversion = null, MemberDescription explicitConversion = null)
		{
			Quality = quality;
			IsNatural = isNatural;
			Implicit = implicitConversion;
			Explicit = explicitConversion;
		}

		public TypeConversion Expand(MemberDescription implicitConversion, MemberDescription explicitConversion)
		{
			implicitConversion = implicitConversion ?? Implicit;
			explicitConversion = explicitConversion ?? Explicit;
			if (implicitConversion == Implicit && explicitConversion == Explicit)
			{
				return this;
			}
			return new TypeConversion(Math.Max(Quality, (Implicit != null) ? 0.5f : 0f), IsNatural, implicitConversion, explicitConversion);
		}

		public static bool TryGetTypeConversion(Type fromType, Type toType, out TypeConversion typeConversion)
		{
			if (fromType == null)
			{
				throw new ArgumentNullException("fromType");
			}
			if (toType == null)
			{
				throw new ArgumentNullException("toType");
			}
			TypeTuple2 key = new TypeTuple2(fromType, toType);
			lock (Conversions)
			{
				return Conversions.TryGetValue(key, out typeConversion);
			}
		}

		internal static void UpdateConversions(IEnumerable<TypeDescription> typeDescriptions)
		{
			if (typeDescriptions == null)
			{
				throw new ArgumentNullException("typeDescriptions");
			}
			lock (Conversions)
			{
				foreach (TypeDescription typeDescription3 in typeDescriptions)
				{
					MemberDescription[] conversions = typeDescription3.Conversions;
					foreach (MemberDescription memberDescription in conversions)
					{
						TypeTuple2 key = new TypeTuple2(memberDescription.GetParameterType(0), memberDescription.GetParameterType(-1));
						MemberDescription explicitConversion = (memberDescription.IsImplicitOperator ? null : memberDescription);
						MemberDescription implicitConversion = (memberDescription.IsImplicitOperator ? memberDescription : null);
						TypeConversion value = null;
						TypeConversion typeConversion = null;
						float quality = (memberDescription.IsImplicitOperator ? 0.5f : 0f);
						typeConversion = (Conversions.TryGetValue(key, out value) ? value.Expand(implicitConversion, explicitConversion) : new TypeConversion(quality, isNatural: false, implicitConversion, explicitConversion));
						if (typeConversion != value)
						{
							Conversions[key] = typeConversion;
						}
					}
					TypeDescription[] baseTypes = typeDescription3.BaseTypes;
					foreach (TypeDescription typeDescription in baseTypes)
					{
						TypeTuple2 key2 = new TypeTuple2(typeDescription3, typeDescription);
						float quality2 = ((typeDescription == typeDescription3) ? 1f : 0.9f);
						TypeConversion value2 = null;
						value2 = ((!Conversions.TryGetValue(key2, out value2)) ? new TypeConversion(quality2, isNatural: true) : new TypeConversion(quality2, isNatural: true, value2.Implicit, value2.Explicit));
						Conversions[key2] = value2;
					}
					baseTypes = typeDescription3.Interfaces;
					foreach (TypeDescription typeDescription2 in baseTypes)
					{
						TypeTuple2 key3 = new TypeTuple2(typeDescription3, typeDescription2);
						float quality3 = ((typeDescription2 == typeDescription3) ? 1f : 0.9f);
						TypeConversion value3 = null;
						value3 = ((!Conversions.TryGetValue(key3, out value3)) ? new TypeConversion(quality3, isNatural: true) : new TypeConversion(quality3, isNatural: true, value3.Implicit, value3.Explicit));
						Conversions[key3] = value3;
					}
					if (typeDescription3.IsEnum)
					{
						TypeTuple2 key4 = new TypeTuple2(typeDescription3, typeDescription3.UnderlyingType);
						TypeTuple2 key5 = new TypeTuple2(typeDescription3.UnderlyingType, typeDescription3);
						Conversions[key4] = new TypeConversion(0.7f, isNatural: true);
						Conversions[key5] = new TypeConversion(0.7f, isNatural: true);
					}
				}
			}
		}

		private static void SetNaturalConversion(float quality, Type fromType, params Type[] toTypes)
		{
			if (fromType == null)
			{
				throw new ArgumentNullException("fromType");
			}
			if (toTypes == null)
			{
				throw new ArgumentNullException("toTypes");
			}
			foreach (Type type in toTypes)
			{
				TypeTuple2 key = new TypeTuple2(fromType, type);
				Conversions.Add(key, new TypeConversion(quality, isNatural: true));
			}
		}

		public override string ToString()
		{
			object[] array = new object[4];
			float quality = Quality;
			array[0] = quality.ToString();
			bool isNatural = IsNatural;
			array[1] = isNatural.ToString();
			array[2] = Implicit;
			array[3] = Explicit;
			return string.Format("Quality: {0}, Is Natural: {1}, Implicit: {2}, Explicit: {3}", array);
		}
	}
}
