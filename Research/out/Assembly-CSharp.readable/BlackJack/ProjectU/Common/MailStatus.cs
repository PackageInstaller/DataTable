using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum MailStatus
{
	Unread = 0,
	MarkRead = 1,
	GotAttachments = 2,
	ReadAndGotAttachments = MarkRead | GotAttachments
}
