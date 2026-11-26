using System;
using System.Runtime.CompilerServices;

namespace Azur.Gameplay.Core.Play;

[AttributeUsage(AttributeTargets.Property)]
public class PlayAttribute : Attribute
{
	public string describe;

	public EPlayPriority priority;

	public int order { get; private set; }

	public PlayAttribute(string describe, [CallerLineNumber] int order = 0, EPlayPriority priority = EPlayPriority.Common)
	{
		this.describe = describe;
		this.order = order;
		this.priority = priority;
	}
}
