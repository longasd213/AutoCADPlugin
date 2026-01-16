using Autodesk.AutoCAD.ApplicationServices;
using System;
using System.Windows.Input;

public class RibbonCommandHandler : ICommand
{
    private readonly string _cmd;

    public RibbonCommandHandler(string cmd)
    {
        _cmd = cmd;
    }

    public bool CanExecute(object parameter) => true;
    public event EventHandler CanExecuteChanged;

    public void Execute(object parameter)
    {
        Application.DocumentManager.MdiActiveDocument
            .SendStringToExecute(_cmd + " ", true, false, false);
    }
}
