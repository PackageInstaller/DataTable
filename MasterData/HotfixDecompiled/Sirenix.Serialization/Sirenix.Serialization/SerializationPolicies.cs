namespace Sirenix.Serialization
{
	public static class SerializationPolicies
	{
		private static readonly object LOCK = new object();

		private static volatile ISerializationPolicy everythingPolicy;

		private static volatile ISerializationPolicy unityPolicy;

		private static volatile ISerializationPolicy strictPolicy;

		public static ISerializationPolicy Everything
		{
			get
			{
				if (everythingPolicy == null)
				{
					lock (LOCK)
					{
						if (everythingPolicy == null)
						{
							everythingPolicy = new CustomSerializationPolicy("OdinSerializerPolicies.Everything", allowNonSerializableTypes: true, (MemberInfo member) =>
							{
								if (!(member is FieldInfo))
								{
									return false;
								}
								return Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<OdinSerializeAttribute>(member, inherit: true) || !Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<NonSerializedAttribute>(member, inherit: true);
							});
						}
					}
				}
				return everythingPolicy;
			}
		}

		public static ISerializationPolicy Unity
		{
			get
			{
				if (unityPolicy == null)
				{
					lock (LOCK)
					{
						if (unityPolicy == null)
						{
							Type tupleInterface = typeof(string).Assembly.GetType("System.ITuple") ?? typeof(string).Assembly.GetType("System.ITupleInternal");
							unityPolicy = new CustomSerializationPolicy("OdinSerializerPolicies.Unity", allowNonSerializableTypes: true, (MemberInfo member) =>
							{
								if (member is PropertyInfo)
								{
									PropertyInfo propertyInfo = member as PropertyInfo;
									if (propertyInfo.GetGetMethod(nonPublic: true) == null || propertyInfo.GetSetMethod(nonPublic: true) == null)
									{
										return false;
									}
								}
								if (Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<NonSerializedAttribute>(member, inherit: true) && !Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<OdinSerializeAttribute>(member))
								{
									return false;
								}
								if (member is FieldInfo && ((member as FieldInfo).IsPublic || (member.DeclaringType.IsNestedPrivate && Sirenix.Serialization.Utilities.TypeExtensions.IsDefined<CompilerGeneratedAttribute>(member.DeclaringType)) || (tupleInterface != null && tupleInterface.IsAssignableFrom(member.DeclaringType))))
								{
									return true;
								}
								return Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<SerializeField>(member, inherit: false) || Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<OdinSerializeAttribute>(member, inherit: false) || (UnitySerializationUtility.SerializeReferenceAttributeType != null && member.IsDefined(UnitySerializationUtility.SerializeReferenceAttributeType, inherit: false));
							});
						}
					}
				}
				return unityPolicy;
			}
		}

		public static ISerializationPolicy Strict
		{
			get
			{
				if (strictPolicy == null)
				{
					lock (LOCK)
					{
						if (strictPolicy == null)
						{
							strictPolicy = new CustomSerializationPolicy("OdinSerializerPolicies.Strict", allowNonSerializableTypes: true, (MemberInfo member) =>
							{
								if (member is PropertyInfo && !Sirenix.Serialization.Utilities.PropertyInfoExtensions.IsAutoProperty((PropertyInfo)member))
								{
									return false;
								}
								if (Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<NonSerializedAttribute>(member))
								{
									return false;
								}
								if (member is FieldInfo && member.DeclaringType.IsNestedPrivate && Sirenix.Serialization.Utilities.TypeExtensions.IsDefined<CompilerGeneratedAttribute>(member.DeclaringType))
								{
									return true;
								}
								return Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<SerializeField>(member, inherit: false) || Sirenix.Serialization.Utilities.MemberInfoExtensions.IsDefined<OdinSerializeAttribute>(member, inherit: false) || (UnitySerializationUtility.SerializeReferenceAttributeType != null && member.IsDefined(UnitySerializationUtility.SerializeReferenceAttributeType, inherit: false));
							});
						}
					}
				}
				return strictPolicy;
			}
		}

		public static bool TryGetByID(string name, out ISerializationPolicy policy)
		{
			switch (name)
			{
			case "OdinSerializerPolicies.Everything":
				policy = Everything;
				break;
			case "OdinSerializerPolicies.Unity":
				policy = Unity;
				break;
			case "OdinSerializerPolicies.Strict":
				policy = Strict;
				break;
			default:
				policy = null;
				break;
			}
			return policy != null;
		}
	}
}
