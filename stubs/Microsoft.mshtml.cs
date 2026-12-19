namespace mshtml {
public interface IHTMLDocument2 { IHTMLSelectionObject selection { get; } }
public interface IHTMLSelectionObject { object createRange(); }
public interface IHTMLTxtRange { string text { get; } }
}
