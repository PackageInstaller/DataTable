using System;

namespace Lens.Framework.Extension;

public class ControlExecuteInEditorAttribute : Attribute
{
	public string tips { get; set; }

	public ControlExecuteFlags flags { get; set; }

	public ControlExecuteInEditorAttribute()
	{
	}

	public ControlExecuteInEditorAttribute(string tips, ControlExecuteFlags flags = ControlExecuteFlags.None)
	{
		this.flags = flags;
		this.tips = tips;
	}
}
