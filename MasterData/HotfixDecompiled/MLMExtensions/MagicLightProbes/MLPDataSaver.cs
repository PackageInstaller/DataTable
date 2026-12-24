namespace MagicLightProbes
{
	public class MLPDataSaver
	{
		private sealed class CacheBinder<T> : SerializationBinder
		{
			private readonly Type elementType;

			public CacheBinder()
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle.IsGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(List<>))
				{
					Type type = typeFromHandle.GetGenericArguments()[0];
					if (type.FullName == "MagicLightProbes.MagicLightProbes+TempPointData" || type.FullName == "MagicLightProbes.CullingByEquivalentColor+TempPointData" || type.FullName == "MagicLightProbes.FindGeometryIntersections+TempPointData")
					{
						elementType = type;
					}
				}
				if (elementType == null)
				{
					throw new SerializationException("Unsupported MLP cache type: " + typeFromHandle.FullName);
				}
			}

			private bool IsPointAssembly(string name)
			{
				if (!(name == elementType.Assembly.GetName().Name) && !(name == "Game.RenderCore.Editor.MagicLightProbes"))
				{
					return name == "Assembly-CSharp";
				}
				return true;
			}

			public override Type BindToType(string assemblyName, string typeName)
			{
				string name = new AssemblyName(assemblyName).Name;
				if (IsPointAssembly(name))
				{
					if (typeName == elementType.FullName)
					{
						return elementType;
					}
					if (typeName == elementType.FullName + "[]")
					{
						return elementType.MakeArrayType();
					}
				}
				if (name == typeof(float).Assembly.GetName().Name)
				{
					if (typeName == "System.Single[]")
					{
						return typeof(float[]);
					}
					string text = "System.Collections.Generic.List`1[[" + elementType.FullName + ", ";
					if (typeName.StartsWith(text, StringComparison.Ordinal) && typeName.EndsWith("]]", StringComparison.Ordinal))
					{
						string assemblyName2 = typeName.Substring(text.Length, typeName.Length - text.Length - 2);
						if (IsPointAssembly(new AssemblyName(assemblyName2).Name))
						{
							return typeof(T);
						}
					}
				}
				throw new SerializationException("Unsupported type in MLP cache: " + typeName);
			}
		}

		public static void SaveData<T>(T data, string fullFilePath, string consoleString = "")
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(fullFilePath, FileMode.Create);
				binaryFormatter.Serialize(fileStream, data);
				fileStream.Close();
				if (consoleString.Length > 0)
				{
					UnityEngine.Debug.Log(consoleString);
				}
			}
			catch (Exception message)
			{
				UnityEngine.Debug.LogError(message);
				fileStream?.Dispose();
			}
		}

		public static bool TryLoadData<T>(string fullFilePath, out T data, out string error)
		{
			data = default;
			error = null;
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter
				{
					Binder = new CacheBinder<T>()
				};
				using (FileStream serializationStream = new FileStream(fullFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					object obj = binaryFormatter.Deserialize(serializationStream);
					if (!(obj is T))
					{
						throw new SerializationException("MLP cache does not match the expected data type.");
					}
					data = (T)obj;
				}
				return true;
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SerializationException || ex is ArgumentException || ex is InvalidCastException)
			{
				error = ex.Message;
				return false;
			}
		}

		public static T LoadData<T>(T dataRecipient, string fullFilePath, string consoleStringSuccess = "", string consoleStringFail = "")
		{
			if (!TryLoadData<T>(fullFilePath, out var data, out var error))
			{
				throw new SerializationException("Cannot read MLP cache " + fullFilePath + ": " + error);
			}
			if (!string.IsNullOrEmpty(consoleStringSuccess))
			{
				UnityEngine.Debug.Log(consoleStringSuccess);
			}
			return data;
		}
	}
}
