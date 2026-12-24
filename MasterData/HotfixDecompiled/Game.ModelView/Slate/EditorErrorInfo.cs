namespace Slate
{
	public struct EditorErrorInfo
	{
		public EditorErrorLevel level;

		public string description;

		public IDirectable target;

		private EditorErrorInfo(string description, EditorErrorLevel level = EditorErrorLevel.Error, IDirectable target = null)
		{
			this.description = description;
			this.level = level;
			this.target = target;
		}

		public static EditorErrorInfo Info(string desc, IDirectable target = null)
		{
			return new EditorErrorInfo(desc, (EditorErrorLevel)(0), target);
		}

		public static EditorErrorInfo Warning(string desc, IDirectable target = null)
		{
			return new EditorErrorInfo(desc, (EditorErrorLevel)(1), target);
		}

		public static EditorErrorInfo Error(string desc, IDirectable target = null)
		{
			return new EditorErrorInfo(desc, (EditorErrorLevel)2, target);
		}
	}
}
