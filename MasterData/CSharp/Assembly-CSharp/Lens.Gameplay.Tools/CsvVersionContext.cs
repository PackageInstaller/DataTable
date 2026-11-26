using System;

namespace Lens.Gameplay.Tools;

public sealed class CsvVersionContext
{
	public static readonly CsvVersionContext Unavailable = new CsvVersionContext("", null);

	private readonly Func<string, string, bool, bool> m_Contains;

	public string Key { get; }

	public CsvVersionContext(string key, Func<string, string, bool, bool> contains)
	{
		Key = key ?? string.Empty;
		m_Contains = contains;
	}

	public void RequireVersion()
	{
		if (string.IsNullOrEmpty(Key) || m_Contains == null)
		{
			throw new InvalidOperationException("CSV 版本读写需要有效的 Editor 版本，请先确认当前分支。");
		}
	}

	public bool IncludesColumn(string range, bool ignorePatch = false)
	{
		if (string.IsNullOrWhiteSpace(range))
		{
			return true;
		}
		string[] array = range.Trim().Split('#');
		if (array.Length != 2 || string.IsNullOrWhiteSpace(array[0]))
		{
			throw new FormatException("CSV 列版本格式错误：" + range + "，应为 开始版本#结束版本。");
		}
		return IncludesRange(array[0], array[1], ignorePatch);
	}

	public bool IncludesRange(string start, string end, bool ignorePatch = false)
	{
		RequireVersion();
		if (string.IsNullOrWhiteSpace(start))
		{
			throw new FormatException("CSV 行版本缺少 start。");
		}
		return m_Contains(start.Trim(), (end ?? string.Empty).Trim(), ignorePatch);
	}
}
