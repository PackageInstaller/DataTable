namespace Index
{
	public interface ISRDebuggerAdapter
	{
		void Initialize(bool manualInitialization, bool debugEnabled);

		object CreateOptionContainer();

		void AddOptionContainer(object container);

		object CreateOptionDefinition(Type parameterType, string name, Func<object> getter, Action<object> setter, string category, int sortPriority);

		object CreateMethodOption(string name, Action callback, string category, int sortPriority);

		void AddOption(object container, object option);
	}
}
