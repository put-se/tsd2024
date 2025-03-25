import { RandomList } from './RandomList';

// Mock data (similar to your C# GoldPrice model)
interface GoldPrice {
    date: Date;
    price: number;
}

const mockPrices: GoldPrice[] = [
    { date: new Date('2023-01-01'), price: 1800.50 },
    { date: new Date('2023-01-02'), price: 1825.75 },
];

const goldPriceList = new RandomList<GoldPrice>();
mockPrices.forEach(price => goldPriceList.add(price));

// Print 3 random selections (up to index 1)
for (let i = 0; i < 3; i++) {
    const randomPrice = goldPriceList.get(1); // Gets from first 2 items
    console.log(`Random pick #${i + 1}: 
      Date: ${randomPrice.date.toISOString().split('T')[0]}, 
      Price: $${randomPrice.price.toFixed(2)}`);
}