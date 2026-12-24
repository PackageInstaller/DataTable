namespace MidasPay
{
	public class JsonSerializable
	{
		public Dictionary<string, object> JsonDict
		{
			get
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (FieldInfo item in JsonInfo.GetInfo(this))
				{
					object[] customAttributes = item.GetCustomAttributes(typeof(JsonProp), inherit: true);
					if (customAttributes == null || customAttributes.Length < 1)
					{
						continue;
					}
					object[] customAttributes2 = item.GetCustomAttributes(typeof(JsonListProp), inherit: true);
					JsonProp obj = customAttributes[0] as JsonProp;
					JsonListProp jsonListProp = null;
					if (customAttributes2 != null && customAttributes2.Length != 0)
					{
						jsonListProp = (JsonListProp)customAttributes2[0];
					}
					if (obj == null)
					{
						continue;
					}
					object obj2 = null;
					try
					{
						obj2 = item.GetValue(this);
					}
					catch (TargetException ex)
					{
						ULog.Log(ex.Message);
					}
					catch (NotSupportedException ex2)
					{
						ULog.Log(ex2.Message);
					}
					catch (FieldAccessException ex3)
					{
						ULog.Log(ex3.Message);
					}
					catch (ArgumentException ex4)
					{
						ULog.Log(ex4.Message);
					}
					if (obj2 == null)
					{
						continue;
					}
					if (jsonListProp != null)
					{
						if (obj2 is IList value)
						{
							dictionary[item.Name] = value;
						}
					}
					else if (typeof(JsonSerializable).IsAssignableFrom(item.FieldType))
					{
						dictionary[item.Name] = (obj2 as JsonSerializable).JsonDict;
					}
					else
					{
						dictionary[item.Name] = obj2;
					}
				}
				return dictionary;
			}
		}

		public Dictionary<string, object> UnityJsonDict
		{
			get
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (FieldInfo item in JsonInfo.GetInfo(this))
				{
					object[] customAttributes = item.GetCustomAttributes(typeof(JsonProp), inherit: true);
					if (customAttributes == null || customAttributes.Length < 1)
					{
						continue;
					}
					object[] customAttributes2 = item.GetCustomAttributes(typeof(JsonListProp), inherit: true);
					JsonProp jsonProp = customAttributes[0] as JsonProp;
					JsonListProp jsonListProp = null;
					if (customAttributes2 != null && customAttributes2.Length != 0)
					{
						jsonListProp = (JsonListProp)customAttributes2[0];
					}
					if (jsonProp == null)
					{
						continue;
					}
					object obj = null;
					try
					{
						obj = item.GetValue(this);
					}
					catch (TargetException ex)
					{
						ULog.Log(ex.Message);
					}
					catch (NotSupportedException ex2)
					{
						ULog.Log(ex2.Message);
					}
					catch (FieldAccessException ex3)
					{
						ULog.Log(ex3.Message);
					}
					catch (ArgumentException ex4)
					{
						ULog.Log(ex4.Message);
					}
					if (obj == null)
					{
						continue;
					}
					if (jsonListProp != null)
					{
						if (obj is IList value)
						{
							dictionary[jsonProp.Name] = value;
						}
					}
					else if (typeof(JsonSerializable).IsAssignableFrom(item.FieldType))
					{
						dictionary[jsonProp.Name] = (obj as JsonSerializable).UnityJsonDict;
					}
					else
					{
						dictionary[jsonProp.Name] = obj;
					}
				}
				return dictionary;
			}
		}

		public JsonSerializable()
		{
		}

		public JsonSerializable(object json)
		{
			if (json == null)
			{
				throw new ArgumentNullException("json cannot be null");
			}
			if (!(json is Dictionary<string, object> dictionary))
			{
				throw new ArgumentException("we take Dictionary<string,object> only");
			}
			foreach (FieldInfo item in JsonInfo.GetInfo(this))
			{
				object[] customAttributes = item.GetCustomAttributes(typeof(JsonProp), inherit: true);
				if (customAttributes == null || customAttributes.Length < 1)
				{
					continue;
				}
				object[] customAttributes2 = item.GetCustomAttributes(typeof(JsonListProp), inherit: true);
				JsonProp jsonProp = customAttributes[0] as JsonProp;
				JsonListProp jsonListProp = null;
				if (customAttributes2 != null && customAttributes2.Length != 0)
				{
					jsonListProp = (JsonListProp)customAttributes2[0];
				}
				if (jsonProp == null)
				{
					continue;
				}
				try
				{
					object value = null;
					if (!dictionary.TryGetValue(jsonProp.Name, out value))
					{
						continue;
					}
					if (jsonListProp != null)
					{
						if (!(value is IList list))
						{
							continue;
						}
						object value2 = item.GetValue(this);
						IList list2 = null;
						if (value2 == null)
						{
							list2 = (IList)Activator.CreateInstance(item.FieldType);
						}
						if (list2 == null)
						{
							continue;
						}
						foreach (object item2 in list)
						{
							object obj = item2;
							if (obj != null && typeof(Dictionary<string, object>).IsAssignableFrom(obj.GetType()))
							{
								object value3 = Activator.CreateInstance(jsonListProp.ElementType, item2);
								list2.Add(value3);
							}
							else
							{
								list2.Add(Convert.ChangeType(item2, jsonListProp.ElementType));
							}
						}
						item.SetValue(this, list2);
						continue;
					}
					if (typeof(JsonSerializable).IsAssignableFrom(item.FieldType))
					{
						object obj2 = JsonInfo.InstantiateType(item.FieldType, value);
						if (obj2 != null)
						{
							item.SetValue(this, obj2);
						}
					}
					else
					{
						item.SetValue(this, Convert.ChangeType(value, item.FieldType));
					}
				}
				catch (FieldAccessException ex)
				{
					ULog.Log(ex.Message);
				}
				catch (TargetException ex2)
				{
					ULog.Log(ex2.Message);
				}
				catch (ArgumentException ex3)
				{
					ULog.Log(ex3.Message);
				}
			}
		}

		public JsonSerializable(string json)
			: this(Json.Deserialize(json))
		{
		}

		public override string ToString()
		{
			return Json.Serialize(UnityJsonDict);
		}

		public string ToUnityString()
		{
			return Json.Serialize(JsonDict);
		}
	}
}
