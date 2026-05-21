using Lab_12.Data;
using Lab_12.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab_12.ViewModels;

public class ContactsListViewModel : INotifyPropertyChanged
{
    private readonly ApplicationContext _context;

    private ObservableCollection<Contact> _contacts = new();

    public ObservableCollection<Contact> Contacts
    {
        get => _contacts;
        set
        {
            _contacts = value;
            OnPropertyChanged();
        }
    }

    public ContactsListViewModel(ApplicationContext context)
    {
        _context = context;
        LoadContacts();
    }

    private void LoadContacts()
    {
        var contactsFromDb = _context.Contacts.ToList();
        Contacts = new ObservableCollection<Contact>(contactsFromDb);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}